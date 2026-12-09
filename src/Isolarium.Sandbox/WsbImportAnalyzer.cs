using System.Xml;
using System.Xml.Linq;
using Isolarium.Core.Checks;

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
            checks.Add(new("Format", CheckStatus.Error,
                $"Die Datei ist kein gültiges XML (Zeile {ex.LineNumber}, Spalte {ex.LinePosition}) und lässt sich deshalb nicht verwenden.",
                "Eine andere Datei wählen oder die Datei in einem Texteditor reparieren."));
            return new(null, checks, null);
        }

        if (!string.Equals(root.Name.LocalName, "Configuration", StringComparison.OrdinalIgnoreCase))
        {
            checks.Add(new("Format", CheckStatus.Error,
                $"Die Datei ist keine Konfiguration für Windows Sandbox (oberstes Element „{root.Name.LocalName}“ statt „Configuration“).",
                "Eine andere Datei wählen."));
            return new(null, checks, null);
        }

        checks.Add(new("Format", CheckStatus.Ok, "Gültige Konfiguration für Windows Sandbox."));

        SandboxSettings settings;
        try
        {
            settings = SandboxProfileStore.FromElementsOf(root);
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or NotSupportedException)
        {
            checks.Add(new("Format", CheckStatus.Error, $"Die Einstellungen lassen sich nicht lesen: {ex.Message}"));
            return new(null, checks, null);
        }

        AddUnknownEntries(root, checks);
        AddShares(root, settings, checks, pathState);

        var command = Child(Child(root, "LogonCommand"), "Command")?.Value.Trim();
        if (string.IsNullOrEmpty(command))
            command = null;
        checks.Add(command is null
            ? new("Startbefehl", CheckStatus.Ok, "Kein Startbefehl – nach dem Start wird nichts automatisch ausgeführt.")
            : new("Startbefehl", CheckStatus.Info,
                $"Nach dem Start führt die Sandbox automatisch aus: {command}",
                "Bitte prüfen, ob Sie diesem Befehl vertrauen. Er lässt sich später unter „Bearbeiten“ ändern."));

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
                unknown.Add($"„{name}“");
                continue;
            }

            if (SwitchElements.Contains(name, StringComparer.OrdinalIgnoreCase)
                && element.Value.Trim() is var value
                && !new[] { "Enable", "Disable", "Default" }.Contains(value, StringComparer.OrdinalIgnoreCase))
                unknown.Add($"„{name}“ mit unbekanntem Wert „{value}“");
            else if (string.Equals(name, "MemoryInMB", StringComparison.OrdinalIgnoreCase) && !int.TryParse(element.Value.Trim(), out _))
                unknown.Add($"„MemoryInMB“ mit ungültigem Wert „{element.Value.Trim()}“");
            else if (string.Equals(name, "MappedFolders", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var folder in element.Elements())
                {
                    if (!string.Equals(folder.Name.LocalName, "MappedFolder", StringComparison.OrdinalIgnoreCase))
                        unknown.Add($"„{folder.Name.LocalName}“ in „MappedFolders“");
                    else
                        unknown.AddRange(folder.Elements()
                            .Where(e => !new[] { "HostFolder", "SandboxFolder", "ReadOnly" }.Contains(e.Name.LocalName, StringComparer.OrdinalIgnoreCase))
                            .Select(e => $"„{e.Name.LocalName}“ in „MappedFolder“"));
                }
            }
            else if (string.Equals(name, "LogonCommand", StringComparison.OrdinalIgnoreCase))
                unknown.AddRange(element.Elements()
                    .Where(e => !string.Equals(e.Name.LocalName, "Command", StringComparison.OrdinalIgnoreCase))
                    .Select(e => $"„{e.Name.LocalName}“ in „LogonCommand“"));
        }

        var notSupported = root.Elements()
            .Where(e => NotSupportedByApp.Contains(e.Name.LocalName, StringComparer.OrdinalIgnoreCase))
            .Select(e => $"„{e.Name.LocalName}“")
            .ToList();

        if (unknown.Count > 0)
            checks.Add(new("Unbekannte Einträge", CheckStatus.Warning,
                $"Diese Einträge kennt die App nicht: {string.Join(", ", unknown)}. Windows Sandbox ignoriert sie oder lehnt den Start ab.",
                "Beim Bearbeiten und Speichern in dieser App fallen sie weg."));
        if (notSupported.Count > 0)
            checks.Add(new("Nicht übernommene Einstellungen", CheckStatus.Warning,
                $"Windows Sandbox kennt {string.Join(", ", notSupported)}, diese App bildet es aber nicht ab. Die Datei wird unverändert kopiert und wirkt also zunächst.",
                "Beim Bearbeiten und Speichern in dieser App fällt die Einstellung weg."));
        if (unknown.Count == 0 && notSupported.Count == 0)
            checks.Add(new("Einträge", CheckStatus.Ok, "Alle Einträge sind bekannt."));
    }

    private static void AddShares(XElement root, SandboxSettings settings, List<CheckResult> checks, Func<string, PathState> pathState)
    {
        var folders = Child(root, "MappedFolders")?.Elements()
            .Where(e => string.Equals(e.Name.LocalName, "MappedFolder", StringComparison.OrdinalIgnoreCase))
            .ToList() ?? [];

        if (folders.Count == 0)
        {
            checks.Add(new("Freigaben", CheckStatus.Ok, "Keine Ordner dieses Rechners freigegeben."));
            return;
        }

        var empty = folders.Count(f => string.IsNullOrWhiteSpace(Child(f, "HostFolder")?.Value));
        if (empty > 0)
            checks.Add(new("Freigaben", CheckStatus.Warning,
                empty == 1 ? "Eine Freigabe hat keinen Pfad (HostFolder) und wird übergangen." : $"{empty} Freigaben haben keinen Pfad (HostFolder) und werden übergangen."));

        var writable = settings.Shares.Where(s => s.AllowWrite).ToList();
        foreach (var share in writable)
            checks.Add(new("Schreibzugriff", CheckStatus.Warning,
                $"Die Sandbox darf in „{share.Path}“ schreiben: Programme in der Sandbox können dort Dateien ändern und löschen.",
                "Wenn das nicht nötig ist, später unter „Bearbeiten“ auf „nur lesen“ stellen."));
        if (writable.Count == 0)
            checks.Add(new("Freigaben", CheckStatus.Ok,
                settings.Shares.Count == 1 ? "Eine Freigabe, nur lesbar." : $"{settings.Shares.Count} Freigaben, alle nur lesbar."));

        foreach (var share in settings.Shares)
        {
            switch (pathState(share.Path))
            {
                case PathState.Missing:
                    checks.Add(new("Pfad fehlt", CheckStatus.Warning,
                        $"„{share.Path}“ gibt es auf diesem Rechner nicht. Ohne den Pfad startet die Sandbox nicht.",
                        "Lässt sich später unter „Bearbeiten“ anpassen."));
                    break;
                case PathState.Unreachable:
                    checks.Add(new("Pfad nicht erreichbar", CheckStatus.Warning,
                        $"„{share.Path}“ antwortet nicht (z. B. Server oder Netzlaufwerk nicht erreichbar).",
                        "Lässt sich später unter „Bearbeiten“ anpassen."));
                    break;
            }
        }
    }

    /// <summary>Kind-Element ohne Rücksicht auf Groß-/Kleinschreibung.</summary>
    internal static XElement? Child(XElement? parent, string name) =>
        parent?.Elements().FirstOrDefault(e => string.Equals(e.Name.LocalName, name, StringComparison.OrdinalIgnoreCase));
}
