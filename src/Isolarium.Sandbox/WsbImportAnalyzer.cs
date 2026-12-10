using System.Xml;
using System.Xml.Linq;
using Isolarium.Core.Checks;
using Isolarium.Core.Localization;
using Isolarium.Sandbox.Resources;

namespace Isolarium.Sandbox;

/// <summary>Ergebnis der Prüfung einer fremden .wsb-Datei vor dem Hinzufügen.</summary>
/// <param name="Settings">Gelesene Einstellungen; null bei ungültiger Datei.</param>
/// <param name="LogonCommand">Startbefehl der Datei (so, wie Windows Sandbox ihn ausführt); null = keiner.</param>
public sealed record WsbImportReport(SandboxSettings? Settings, IReadOnlyList<CheckResult> Checks, string? LogonCommand)
{
    public bool HasErrors => Checks.Any(c => c.Status == CheckStatus.Error);
}

/// <summary>
/// Prüft eine vorhandene .wsb-Datei, bevor sie als Profil übernommen wird. Ausgewertet werden die
/// XML-Elemente – also das, was Windows Sandbox wirklich ausführt –, nicht ein eventueller
/// Metadaten-Kommentar dieser App.
/// </summary>
public static class WsbImportAnalyzer
{
    /// <summary>Größte zulässige Datei (eine .wsb-Datei ist wenige KB groß).</summary>
    public const long MaxFileBytes = 1024 * 1024;

    /// <summary>Einträge, die Windows Sandbox kennt (Groß-/Kleinschreibung egal).</summary>
    private static readonly string[] KnownElements =
    [
        "vGPU", "Networking", "MappedFolders", "LogonCommand", "MemoryInMB", "AudioInput", "VideoInput",
        "ProtectedClient", "PrinterRedirection", "ClipboardRedirection",
    ];

    /// <summary>Einträge, die Windows kennt, diese App aber nicht abbildet.</summary>
    private static readonly string[] NotSupportedByApp = ["ProtectedClient"];

    /// <summary>Einträge mit den Werten Enable/Disable/Default.</summary>
    private static readonly string[] SwitchElements =
        ["vGPU", "Networking", "AudioInput", "VideoInput", "ProtectedClient", "PrinterRedirection", "ClipboardRedirection"];

    /// <summary>Prüft den Inhalt einer .wsb-Datei.</summary>
    /// <param name="pathState">Fragt ab, ob es einen freigegebenen Pfad gibt (darf blockieren, wird im Hintergrund aufgerufen).</param>
    public static WsbImportReport Analyze(string text, Func<string, PathState> pathState)
    {
        var checks = new List<CheckResult>();

        XElement root;
        try
        {
            root = XElement.Parse(text);
        }
        catch (XmlException ex)
        {
            checks.Add(new(SandboxStrings.Import_Title_Format, CheckStatus.Error,
                Loc.Format(SandboxStrings.Import_InvalidXml, ("line", ex.LineNumber), ("column", ex.LinePosition)),
                SandboxStrings.Import_InvalidXml_Action));
            return new(null, checks, null);
        }

        if (!string.Equals(root.Name.LocalName, "Configuration", StringComparison.OrdinalIgnoreCase))
        {
            checks.Add(new(SandboxStrings.Import_Title_Format, CheckStatus.Error,
                Loc.Format(SandboxStrings.Import_NotConfiguration, ("element", root.Name.LocalName)),
                SandboxStrings.Import_ChooseOther));
            return new(null, checks, null);
        }

        checks.Add(new(SandboxStrings.Import_Title_Format, CheckStatus.Ok, SandboxStrings.Import_Valid));

        SandboxSettings settings;
        try
        {
            settings = SandboxProfileStore.FromElementsOf(root);
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or NotSupportedException)
        {
            checks.Add(new(SandboxStrings.Import_Title_Format, CheckStatus.Error,
                Loc.Format(SandboxStrings.Import_SettingsUnreadable, ("message", ex.Message))));
            return new(null, checks, null);
        }

        AddUnknownEntries(root, checks);
        AddShares(root, settings, checks, pathState);

        var command = Child(Child(root, "LogonCommand"), "Command")?.Value.Trim();
        if (string.IsNullOrEmpty(command))
            command = null;
        checks.Add(command is null
            ? new(SandboxStrings.Import_Title_LogonCommand, CheckStatus.Ok, SandboxStrings.Import_NoLogonCommand)
            : new(SandboxStrings.Import_Title_LogonCommand, CheckStatus.Info,
                Loc.Format(SandboxStrings.Import_LogonCommand, ("command", command)),
                SandboxStrings.Import_LogonCommand_Action));

        return new(settings, checks, command);
    }

    private static void AddUnknownEntries(XElement root, List<CheckResult> checks)
    {
        var unknown = new List<string>();
        foreach (var element in root.Elements())
        {
            var name = element.Name.LocalName;
            if (!KnownElements.Contains(name, StringComparer.OrdinalIgnoreCase))
            {
                unknown.Add(Entry(name));
                continue;
            }

            if (SwitchElements.Contains(name, StringComparer.OrdinalIgnoreCase)
                && element.Value.Trim() is var value
                && !new[] { "Enable", "Disable", "Default" }.Contains(value, StringComparer.OrdinalIgnoreCase))
                unknown.Add(Loc.Format(SandboxStrings.Import_Entry_UnknownValue, ("name", name), ("value", value)));
            else if (string.Equals(name, "MemoryInMB", StringComparison.OrdinalIgnoreCase) && !int.TryParse(element.Value.Trim(), out _))
                unknown.Add(Loc.Format(SandboxStrings.Import_Entry_InvalidMemory, ("value", element.Value.Trim())));
            else if (string.Equals(name, "MappedFolders", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var folder in element.Elements())
                {
                    if (!string.Equals(folder.Name.LocalName, "MappedFolder", StringComparison.OrdinalIgnoreCase))
                        unknown.Add(Inside(folder.Name.LocalName, "MappedFolders"));
                    else
                        unknown.AddRange(folder.Elements()
                            .Where(e => !new[] { "HostFolder", "SandboxFolder", "ReadOnly" }.Contains(e.Name.LocalName, StringComparer.OrdinalIgnoreCase))
                            .Select(e => Inside(e.Name.LocalName, "MappedFolder")));
                }
            }
            else if (string.Equals(name, "LogonCommand", StringComparison.OrdinalIgnoreCase))
                unknown.AddRange(element.Elements()
                    .Where(e => !string.Equals(e.Name.LocalName, "Command", StringComparison.OrdinalIgnoreCase))
                    .Select(e => Inside(e.Name.LocalName, "LogonCommand")));
        }

        var notSupported = root.Elements()
            .Where(e => NotSupportedByApp.Contains(e.Name.LocalName, StringComparer.OrdinalIgnoreCase))
            .Select(e => Entry(e.Name.LocalName))
            .ToList();

        if (unknown.Count > 0)
            checks.Add(new(SandboxStrings.Import_Title_Unknown, CheckStatus.Warning,
                Loc.Format(SandboxStrings.Import_Unknown, ("entries", Loc.List(unknown))),
                SandboxStrings.Import_Unknown_Action));
        if (notSupported.Count > 0)
            checks.Add(new(SandboxStrings.Import_Title_NotSupported, CheckStatus.Warning,
                Loc.Format(SandboxStrings.Import_NotSupported, ("entries", Loc.List(notSupported))),
                SandboxStrings.Import_NotSupported_Action));
        if (unknown.Count == 0 && notSupported.Count == 0)
            checks.Add(new(SandboxStrings.Import_Title_Entries, CheckStatus.Ok, SandboxStrings.Import_AllKnown));
    }

    private static string Entry(string name) => Loc.Format(SandboxStrings.Import_Entry, ("name", name));

    private static string Inside(string name, string parent) =>
        Loc.Format(SandboxStrings.Import_Entry_Inside, ("name", name), ("parent", parent));

    private static void AddShares(XElement root, SandboxSettings settings, List<CheckResult> checks, Func<string, PathState> pathState)
    {
        var folders = Child(root, "MappedFolders")?.Elements()
            .Where(e => string.Equals(e.Name.LocalName, "MappedFolder", StringComparison.OrdinalIgnoreCase))
            .ToList() ?? [];

        if (folders.Count == 0)
        {
            checks.Add(new(SandboxStrings.Import_Title_Shares, CheckStatus.Ok, SandboxStrings.Import_NoShares));
            return;
        }

        var empty = folders.Count(f => string.IsNullOrWhiteSpace(Child(f, "HostFolder")?.Value));
        if (empty > 0)
            checks.Add(new(SandboxStrings.Import_Title_Shares, CheckStatus.Warning,
                Loc.Format(SandboxStrings.Import_EmptyHostFolder, ("count", empty))));

        var writable = settings.Shares.Where(s => s.AllowWrite).ToList();
        foreach (var share in writable)
            checks.Add(new(SandboxStrings.Import_Title_WriteAccess, CheckStatus.Warning,
                Loc.Format(SandboxStrings.Import_Writable, ("path", share.Path)),
                SandboxStrings.Import_Writable_Action));
        if (writable.Count == 0)
            checks.Add(new(SandboxStrings.Import_Title_Shares, CheckStatus.Ok,
                Loc.Format(SandboxStrings.Import_ReadOnlyShares, ("count", settings.Shares.Count))));

        foreach (var share in settings.Shares)
        {
            switch (pathState(share.Path))
            {
                case PathState.Missing:
                    checks.Add(new(SandboxStrings.Import_Title_PathMissing, CheckStatus.Warning,
                        Loc.Format(SandboxStrings.Import_PathMissing, ("path", share.Path)),
                        SandboxStrings.Import_EditLater));
                    break;
                case PathState.Unreachable:
                    checks.Add(new(SandboxStrings.Import_Title_PathUnreachable, CheckStatus.Warning,
                        Loc.Format(SandboxStrings.Import_PathUnreachable, ("path", share.Path)),
                        SandboxStrings.Import_EditLater));
                    break;
            }
        }
    }

    /// <summary>Kind-Element ohne Rücksicht auf Groß-/Kleinschreibung.</summary>
    internal static XElement? Child(XElement? parent, string name) =>
        parent?.Elements().FirstOrDefault(e => string.Equals(e.Name.LocalName, name, StringComparison.OrdinalIgnoreCase));
}
