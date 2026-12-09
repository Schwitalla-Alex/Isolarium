using Isolarium.Sandbox;

namespace Isolarium.App.Features.HyperV.ViewModels;

/// <summary>Ein Sandbox-Profil (.wsb) in der Übersicht.</summary>
public sealed class SandboxProfileItemViewModel(string name, string filePath) : EntryItemViewModel
{
    private string _name = name;

    public override EntryKind Kind => EntryKind.Sandbox;

    public override string Name => _name;

    public string FilePath { get; private set; } = filePath;

    /// <summary>Gespeicherte Einstellungen; null, wenn die Datei nicht lesbar ist.</summary>
    public SandboxSettings? Settings { get; private set; }

    /// <summary>Warum das Profil nicht gelesen werden konnte.</summary>
    public string? LoadError { get; private set; }

    /// <summary>Läuft gerade eine Sandbox, die die App mit diesem Profil gestartet hat?</summary>
    public bool IsRunning { get; private set; }

    public bool IsWindowOpen { get; private set; }

    /// <summary>ID aus „wsb list“, solange sie läuft.</summary>
    public string? SandboxId { get; private set; }

    /// <summary>True, solange eine Aktion (Prüfen, Starten, Beenden) läuft.</summary>
    public bool IsBusy { get; private set; }

    public string? BusyText { get; private set; }

    public override string StatusText =>
        IsBusy && BusyText is { } busy ? busy
        : LoadError is not null ? "Profil nicht lesbar"
        : !IsRunning ? "Bereit"
        : IsWindowOpen ? "Läuft"
        : "Läuft (Fenster geschlossen)";

    public override EntryDot Dot => IsBusy ? EntryDot.Busy
        : LoadError is not null ? EntryDot.Critical
        : IsRunning ? EntryDot.Good
        : EntryDot.Neutral;

    // ---------------------------------------------------------------- Details

    public IReadOnlyList<string> SharesLines => Settings is null ? []
        : Settings.Shares.Count == 0 ? ["Keine – die Sandbox sieht keine Dateien dieses Rechners."]
        : Settings.Shares.Select(s => $"{s.Path} ({(s.AllowWrite ? "lesen und schreiben" : "nur lesen")})").ToList();

    public string NetworkingText => Settings is null ? "–" : Settings.Networking ? "an" : "aus";

    public string MemoryText => Settings is null ? "–" : $"{Settings.MemoryMB} MB";

    public string DevicesText
    {
        get
        {
            if (Settings is null)
                return "–";
            var on = new List<string>();
            if (Settings.Clipboard) on.Add("Zwischenablage");
            if (Settings.Printer) on.Add("Drucker");
            if (Settings.Microphone) on.Add("Mikrofon");
            if (Settings.Camera) on.Add("Kamera");
            if (Settings.VGpu) on.Add("Grafikkarte (vGPU)");
            return on.Count == 0 ? "keine" : string.Join(", ", on);
        }
    }

    public string LogonCommandText => string.IsNullOrWhiteSpace(Settings?.LogonCommand) ? "–" : Settings!.LogonCommand!;

    // ---------------------------------------------------------------- Abgleich

    /// <summary>Übernimmt die Profildatei (nach Laden oder Umbenennen); meldet nur bei echter Änderung.</summary>
    public bool Update(string name, string filePath, SandboxSettings? settings, string? loadError)
    {
        // Einstellungen über den Dateiinhalt vergleichen (die Freigabenliste ist keine Wertgleichheit).
        if (name == _name && filePath == FilePath && loadError == LoadError
            && (settings is null ? Settings is null : Settings is not null && SandboxProfileStore.ToWsb(settings) == SandboxProfileStore.ToWsb(Settings)))
            return false;
        _name = name;
        FilePath = filePath;
        Settings = settings;
        LoadError = loadError;
        NotifyAll();
        return true;
    }

    /// <summary>Übernimmt den Laufzustand; meldet nur bei echter Änderung.</summary>
    public bool SetRunning(bool running, bool windowOpen, string? id)
    {
        if (running == IsRunning && windowOpen == IsWindowOpen && id == SandboxId)
            return false;
        IsRunning = running;
        IsWindowOpen = running && windowOpen;
        SandboxId = running ? id : null;
        NotifyAll();
        return true;
    }

    public void SetBusy(string? busyText)
    {
        IsBusy = busyText is not null;
        BusyText = busyText;
        NotifyAll();
    }
}
