using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Resources;
using Isolarium.Core.Localization;
using Isolarium.Sandbox;

namespace Isolarium.App.Features.Sandbox.ViewModels;

/// <summary>Eine Meldung der Prüfung (Fehler oder Warnung) für die Anzeige.</summary>
public sealed class CheckMessageViewModel(SandboxCheck check)
{
    public SandboxCheck Check { get; } = check;
    public bool IsError => Check.IsError;
    public string Text => Check.Text;

    /// <summary>Segoe-Fluent-Symbol: Fehler (ErrorBadge) oder Warnung (Warning).</summary>
    public string Glyph => IsError ? "\uEA39" : "\uE7BA";
    public string AccessibleName => Loc.Format(IsError ? AppStrings.SandboxCheck_ErrorName : AppStrings.SandboxCheck_WarningName, ("text", Text));

    /// <summary>Name für Bildschirmleser (Einträge einer ItemsControl).</summary>
    public override string ToString() => AccessibleName;
}

/// <summary>Meldungen zu einer Einstellung (z. B. Arbeitsspeicher), direkt unter ihr angezeigt.</summary>
public sealed partial class AreaCheckViewModel : ObservableObject
{
    public ObservableCollection<CheckMessageViewModel> Messages { get; } = [];

    [ObservableProperty]
    public partial bool HasMessages { get; private set; }

    public void Set(IEnumerable<SandboxCheck> checks)
    {
        Messages.Clear();
        foreach (var check in checks)
            Messages.Add(new CheckMessageViewModel(check));
        HasMessages = Messages.Count > 0;
    }
}

/// <summary>Eine Freigabe in der Liste.</summary>
public sealed partial class SandboxShareItemViewModel : ObservableObject
{
    private readonly Action<SandboxShareItemViewModel> _remove;
    private readonly Action _changed;

    public SandboxShareItemViewModel(SandboxShare share, Action<SandboxShareItemViewModel> remove, Action changed)
    {
        _share = share;
        _remove = remove;
        _changed = changed;
        AllowWrite = share.AllowWrite;
    }

    private SandboxShare _share;

    /// <summary>Aktueller Stand der Freigabe (mit Häkchen „Schreibzugriff“).</summary>
    public SandboxShare Share => _share with { AllowWrite = AllowWrite };

    public string Path => _share.Path;

    /// <summary>Z. B. „USB/Wechseldatenträger · Stick“ oder „Ordner“.</summary>
    public string KindText
    {
        get
        {
            var kind = _share.Kind == ShareKind.Drive
                ? SandboxShare.KindText(_share.DriveKind)
                : SandboxShare.IsUncPath(_share.Path) ? AppStrings.SandboxShare_Kind_NetworkFolder
                : _share.DriveKind == DriveKind.Network ? AppStrings.SandboxShare_Kind_NetworkDriveFolder
                : _share.DriveKind == DriveKind.Usb ? AppStrings.SandboxShare_Kind_UsbFolder
                : AppStrings.SandboxShare_Kind_Folder;
            return string.IsNullOrWhiteSpace(_share.Label) ? kind : Loc.Format(AppStrings.SandboxShare_KindWithLabel, ("kind", kind), ("label", _share.Label));
        }
    }

    /// <summary>Standardmäßig aus – Schreibzugriff gibt es nur über das Häkchen.</summary>
    [ObservableProperty]
    public partial bool AllowWrite { get; set; }

    partial void OnAllowWriteChanged(bool value) => _changed();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DetailText))]
    public partial string DesktopName { get; set; } = "";

    /// <summary>Zeile unter dem Pfad, z. B. „Netzlaufwerk · Team · in der Sandbox auf dem Desktop: „Netzlaufwerk S (Team)““.</summary>
    public string DetailText => Loc.Format(AppStrings.SandboxProfile_ShareDetail, ("kind", KindText), ("name", DesktopName));

    /// <summary>Name des Häkchens „Schreibzugriff“ für Bildschirmleser.</summary>
    public string WriteAccessName => Loc.Format(AppStrings.SandboxProfile_WriteAccessFor, ("path", Path));

    /// <summary>Name der Schaltfläche „Entfernen“ für Bildschirmleser.</summary>
    public string RemoveName => Loc.Format(AppStrings.SandboxProfile_RemoveShareName, ("path", Path));

    public ObservableCollection<CheckMessageViewModel> Messages { get; } = [];

    [ObservableProperty]
    public partial bool HasError { get; private set; }

    [ObservableProperty]
    public partial bool HasWarning { get; private set; }

    public void SetMessages(IEnumerable<SandboxCheck> checks)
    {
        Messages.Clear();
        foreach (var check in checks)
            Messages.Add(new CheckMessageViewModel(check));
        HasError = Messages.Any(m => m.IsError);
        HasWarning = !HasError && Messages.Count > 0;
    }

    /// <summary>Netzlaufwerk-Pfad nach dem Start aktualisieren (Laufwerksbuchstabe → aktueller UNC-Pfad).</summary>
    public void UpdateNetworkPath(string? networkPath) => _share = _share with { NetworkPath = networkPath };

    /// <summary>Name für Bildschirmleser, z. B. „S:\, Netzlaufwerk · Team, nur lesbar“.</summary>
    public string AccessibleName => Loc.Format(
        HasError ? AppStrings.SandboxShare_AccessibleNameError
        : HasWarning ? AppStrings.SandboxShare_AccessibleNameWarning
        : AppStrings.SandboxShare_AccessibleName,
        ("path", Path), ("kind", KindText), ("access", AllowWrite ? AppStrings.SandboxShare_WriteAccess : AppStrings.SandboxShare_ReadOnly),
        ("name", DesktopName));

    public override string ToString() => AccessibleName;

    [RelayCommand]
    private void Remove() => _remove(this);
}
