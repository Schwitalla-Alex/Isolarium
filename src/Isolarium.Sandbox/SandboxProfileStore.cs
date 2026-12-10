using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using System.Xml.Linq;
using Isolarium.Core.Localization;
using Isolarium.Sandbox.Resources;

namespace Isolarium.Sandbox;

/// <summary>
/// Speichert Sandbox-Einstellungen als Profil im .wsb-Format (per Doppelklick mit Windows Sandbox
/// startbar). Was die .wsb-Datei nicht abbildet (Laufwerksbuchstabe von Netzlaufwerken, Art und
/// Bezeichnung der Laufwerke), steht zusätzlich als JSON in einem Kommentar am Anfang.
/// </summary>
public sealed class SandboxProfileStore
{
    public const string Extension = ".wsb";
    private const string LastUsedFile = "zuletzt.txt";
    private const string MetadataPrefix = "Isolarium-Profil:";

    /// <summary>Längster zulässiger Profilname.</summary>
    public const int MaxNameLength = 80;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Converters = { new JsonStringEnumConverter() },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public SandboxProfileStore(string folder) => Folder = folder;

    /// <summary>Standardordner: %LOCALAPPDATA%\Isolarium\Sandbox\Profile.</summary>
    public static string DefaultFolder => global::Isolarium.Core.AppDataPaths.In("Sandbox", "Profile");

    public string Folder { get; }

    public IReadOnlyList<string> List()
    {
        if (!Directory.Exists(Folder))
            return [];
        return Directory.EnumerateFiles(Folder, "*" + Extension)
            .Select(Path.GetFileNameWithoutExtension)
            .OfType<string>()
            .Order(StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    /// <summary>Fehlertext für einen ungültigen Profilnamen, sonst null.</summary>
    public static string? ValidateName(string? name)
    {
        var n = name?.Trim() ?? "";
        if (n.Length == 0)
            return SandboxStrings.Profile_NameEmpty;
        if (n.Length > MaxNameLength)
            return Loc.Format(SandboxStrings.Profile_NameTooLong, ("max", MaxNameLength));
        if (n.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || n.EndsWith('.'))
            return SandboxStrings.Profile_NameInvalidChars;
        return null;
    }

    public bool Exists(string name) => File.Exists(PathOf(name));

    public string PathOf(string name) => Path.Combine(Folder, name.Trim() + Extension);

    public void Save(string name, SandboxSettings settings)
    {
        if (ValidateName(name) is { } error)
            throw new ArgumentException(error, nameof(name));

        Directory.CreateDirectory(Folder);
        File.WriteAllText(PathOf(name), ToWsb(settings));
    }

    /// <summary>
    /// Kopiert eine vorhandene .wsb-Datei unverändert als Profil <paramref name="name"/> in den
    /// Profilordner. Das Original bleibt unberührt; ein vorhandenes Profil wird nie überschrieben.
    /// </summary>
    public void Import(string sourcePath, string name)
    {
        if (ValidateName(name) is { } error)
            throw new ArgumentException(error, nameof(name));

        Directory.CreateDirectory(Folder);
        File.Copy(sourcePath, PathOf(name), overwrite: false);
    }

    public SandboxSettings Load(string name) => FromWsb(File.ReadAllText(PathOf(name)));

    public void Delete(string name)
    {
        File.Delete(PathOf(name));
        if (string.Equals(LastUsed, name, StringComparison.OrdinalIgnoreCase))
            LastUsed = null;
    }

    /// <summary>Zuletzt benutztes Profil (wird beim Öffnen des Dialogs vorausgewählt).</summary>
    public string? LastUsed
    {
        get
        {
            var file = Path.Combine(Folder, LastUsedFile);
            if (!File.Exists(file))
                return null;
            var name = File.ReadAllText(file).Trim();
            return name.Length > 0 && Exists(name) ? name : null;
        }
        set
        {
            var file = Path.Combine(Folder, LastUsedFile);
            if (string.IsNullOrWhiteSpace(value))
            {
                if (File.Exists(file))
                    File.Delete(file);
                return;
            }

            Directory.CreateDirectory(Folder);
            File.WriteAllText(file, value.Trim());
        }
    }

    // ---------------------------------------------------------------- Format

    /// <summary>Profil als .wsb-Text (lesbar formatiert, Metadaten im Kommentar).</summary>
    public static string ToWsb(SandboxSettings settings)
    {
        var config = SandboxConfigBuilder.BuildElement(settings);

        // „-“ maskieren: „--“ ist in XML-Kommentaren nicht erlaubt (in Pfaden aber möglich).
        var json = JsonSerializer.Serialize(settings, JsonOptions).Replace("-", "\\u002D", StringComparison.Ordinal);
        config.AddFirst(new XComment($" {MetadataPrefix} {json} "));
        return config.ToString();
    }

    /// <summary>Liest ein Profil – auch fremde .wsb-Dateien ohne Metadaten.</summary>
    public static SandboxSettings FromWsb(string text)
    {
        XElement config;
        try
        {
            config = XElement.Parse(text);
        }
        catch (XmlException ex)
        {
            throw new SandboxException(SandboxStrings.Profile_Corrupt, ex) { TechnicalDetails = ex.Message };
        }

        var metadata = config.Nodes().OfType<XComment>()
            .Select(c => c.Value.Trim())
            .Where(v => v.StartsWith(MetadataPrefix, StringComparison.Ordinal))
            .Select(v => v[MetadataPrefix.Length..])
            .FirstOrDefault();
        if (metadata is not null)
        {
            try
            {
                var settings = JsonSerializer.Deserialize<SandboxSettings>(metadata, JsonOptions);
                if (settings is not null)
                    return settings;
            }
            catch (JsonException)
            {
                // Dann aus den .wsb-Elementen lesen.
            }
        }

        return FromElements(config);
    }

    /// <summary>Liest die Einstellungen nur aus den .wsb-Elementen (ohne Metadaten-Kommentar).</summary>
    public static SandboxSettings FromElementsOf(XElement config) => FromElements(config);

    private static SandboxSettings FromElements(XElement config)
    {
        // Groß-/Kleinschreibung egal: Windows schreibt z. B. „vGPU“, diese App „VGpu“.
        static XElement? El(XElement? parent, string name) => WsbImportAnalyzer.Child(parent, name);
        static bool Is(XElement root, string name, string value) =>
            string.Equals(El(root, name)?.Value.Trim(), value, StringComparison.OrdinalIgnoreCase);

        var shares = (El(config, "MappedFolders")?.Elements()
                .Where(f => string.Equals(f.Name.LocalName, "MappedFolder", StringComparison.OrdinalIgnoreCase)) ?? [])
            .Select(f => (Path: El(f, "HostFolder")?.Value.Trim(), Folder: f))
            .Where(p => !string.IsNullOrEmpty(p.Path))
            .Select(p =>
            {
                var path = p.Path!;
                var isRoot = path.Length <= 3 && SandboxShare.GetDriveLetter(path) is not null;
                return new SandboxShare
                {
                    Path = path,
                    Kind = isRoot ? ShareKind.Drive : ShareKind.Folder,
                    // Ohne ReadOnly-Angabe sicherheitshalber nur lesbar.
                    AllowWrite = Is(p.Folder, "ReadOnly", "false"),
                };
            })
            .ToList();

        var settings = new SandboxSettings
        {
            Shares = shares,
            Networking = !Is(config, "Networking", "Disable"),
            MemoryMB = int.TryParse(El(config, "MemoryInMB")?.Value, out var mb) ? mb : SandboxSettings.DefaultMemoryMB,
            Clipboard = !Is(config, "ClipboardRedirection", "Disable"),
            Printer = Is(config, "PrinterRedirection", "Enable"),
            Microphone = Is(config, "AudioInput", "Enable"),
            Camera = Is(config, "VideoInput", "Enable"),
            VGpu = Is(config, "VGpu", "Enable"),
        };

        var command = El(El(config, "LogonCommand"), "Command")?.Value.Trim();
        // Standard-Startbefehl = kein eigener Befehl. Sprachunabhängig über den Ordner der ersten Freigabe in der Datei
        // selbst; zusätzlich die Namen in jeder bekannten Sprache („Laufwerk D“/„Drive D“), falls der Ordner fehlt.
        var firstSandboxFolder = (El(config, "MappedFolders")?.Elements()
                .Where(f => string.Equals(f.Name.LocalName, "MappedFolder", StringComparison.OrdinalIgnoreCase)) ?? [])
            .Where(f => !string.IsNullOrWhiteSpace(El(f, "HostFolder")?.Value))
            .Select(f => El(f, "SandboxFolder")?.Value.Trim())
            .FirstOrDefault();
        var isDefault = !string.IsNullOrEmpty(command)
                        && ((!string.IsNullOrEmpty(firstSandboxFolder)
                             && string.Equals(command, $"explorer.exe \"{firstSandboxFolder}\"", StringComparison.OrdinalIgnoreCase))
                            || SandboxConfigBuilder.IsDefaultLogonCommand(command, shares));
        return settings with { LogonCommand = string.IsNullOrEmpty(command) || isDefault ? null : command };
    }
}
