using System.Globalization;
using Isolarium.App.Controls;
using Isolarium.App.Resources;
using Isolarium.Core.Localization;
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

    /// <summary>Hinweis in den Details, wenn das Profil nicht lesbar ist; null sonst.</summary>
    public string? LoadErrorText => LoadError is null ? null : Loc.Format(AppStrings.SandboxItem_LoadError, ("error", LoadError));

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
        : LoadError is not null ? AppStrings.SandboxItem_Status_Unreadable
        : !IsRunning ? AppStrings.SandboxItem_Status_Ready
        : IsWindowOpen ? AppStrings.SandboxItem_Status_Running
        : AppStrings.SandboxItem_Status_RunningWindowClosed;

    public override EntryDot Dot => IsBusy ? EntryDot.Busy
        : LoadError is not null ? EntryDot.Critical
        : IsRunning ? EntryDot.Good
        : EntryDot.Neutral;

    // ---------------------------------------------------------------- Details

    /// <summary>Ohne Freigaben der Hinweis „keine“, sonst leer (dann zeigt die Ansicht <see cref="ShareLines"/>).</summary>
    public string? NoSharesText => Settings is { Shares.Count: 0 } ? AppStrings.SandboxItem_NoShares : null;

    /// <summary>
    /// Je Freigabe Pfad und Zugriff getrennt: Der Pfad steht in einem eigenen Element links nach rechts (gekürzt mit
    /// Tooltip), der Zugriff („nur lesen“) als Text der Oberfläche daneben.
    /// </summary>
    public IReadOnlyList<PathLine> ShareLines => Settings is null ? []
        : Settings.Shares.Select(s => new PathLine(AccessText(s.AllowWrite), s.Path)).ToList();

    /// <summary>
    /// Der Zugriff aus „{path} ({access, select, …})“ ohne den Pfad – so bleibt der übersetzte Text aller Sprachen nutzbar.
    /// </summary>
    internal static string AccessText(bool allowWrite)
    {
        const string marker = "\u0001";
        var text = Loc.Format(AppStrings.SandboxItem_Share, ("path", marker), ("access", allowWrite ? "write" : "read"));
        return text.Replace(marker, "", StringComparison.Ordinal).Trim();
    }

    public string NetworkingText => Settings is null ? "–" : Settings.Networking ? AppStrings.SandboxItem_On : AppStrings.SandboxItem_Off;

    public string MemoryText => Settings is null ? "–" : Loc.Format(AppStrings.SandboxItem_MemoryMb, ("mb", Settings.MemoryMB.ToString(UiLanguage.FormatCulture)));

    public string DevicesText
    {
        get
        {
            if (Settings is null)
                return "–";
            var on = new List<string>();
            if (Settings.Clipboard) on.Add(AppStrings.SandboxItem_Device_Clipboard);
            if (Settings.Printer) on.Add(AppStrings.SandboxItem_Device_Printer);
            if (Settings.Microphone) on.Add(AppStrings.SandboxItem_Device_Microphone);
            if (Settings.Camera) on.Add(AppStrings.SandboxItem_Device_Camera);
            if (Settings.VGpu) on.Add(AppStrings.SandboxItem_Device_VGpu);
            return on.Count == 0 ? AppStrings.SandboxItem_Device_None : Loc.List(on);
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
