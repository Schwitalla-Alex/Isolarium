using System.Collections.ObjectModel;
using System.Security.Principal;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Features.Help;
using Isolarium.App.Features.Sandbox.ViewModels;
using Isolarium.App.Resources;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Core.Services;

namespace Isolarium.App.Shell;

/// <summary>Eintrag im Sprachmenü der Statusleiste.</summary>
public sealed record LanguageMenuItem(string Setting, string DisplayName, bool IsChecked);

/// <summary>ViewModel des Hauptfensters: Navigation zwischen den Bereichen, Statusleiste und Sprachwahl.</summary>
public sealed partial class MainWindowViewModel : ObservableObject
{
    private readonly IPrivilegeService _privileges;
    private readonly DisplayIdentity _identity;
    private readonly IUiLanguageService _language;
    private readonly IHelpService? _help;

    public MainWindowViewModel(IEnumerable<IFeatureArea> areas, IPrivilegeService privileges, SandboxStatusViewModel sandbox,
        IUiLanguageService language, DisplayIdentity? identity = null, IHelpService? help = null)
    {
        _privileges = privileges;
        _identity = identity ?? DisplayIdentity.Real;
        _language = language;
        _help = help;
        Sandbox = sandbox;
        sandbox.StartMonitoring();

        Areas = new ObservableCollection<IFeatureArea>(areas.OrderBy(a => a.Order));
        UserText = BuildUserText();
        SelectedArea = Areas.FirstOrDefault();
    }

    public ObservableCollection<IFeatureArea> Areas { get; }

    /// <summary>Windows Sandbox: Zustand in der Statusleiste.</summary>
    public SandboxStatusViewModel Sandbox { get; }

    [ObservableProperty]
    public partial string UserText { get; private set; }

    /// <summary>Die Navigation wird erst eingeblendet, wenn es mehr als einen Bereich gibt.</summary>
    public bool ShowNavigation => Areas.Count > 1;

    [ObservableProperty]
    public partial IFeatureArea? SelectedArea { get; set; }

    /// <summary>Name der aktuellen Oberflächensprache im eigenen Namen (Knopf in der Statusleiste).</summary>
    public string LanguageText => UiLanguage.NativeName(_language.Current.Name);

    /// <summary>Sprachauswahl: „Wie System (…)“ und jede Sprache; angehakt ist die gespeicherte Einstellung.</summary>
    public IReadOnlyList<LanguageMenuItem> LanguageItems =>
        _language.Options.Select(o => new LanguageMenuItem(o.Setting, o.DisplayName,
            string.Equals(o.Setting, _language.Setting, StringComparison.OrdinalIgnoreCase))).ToList();

    /// <summary>
    /// Hinweis unter den Sprachen: Alle Sprachen außer Deutsch und Englisch sind maschinell übersetzt; ein Klick öffnet
    /// „Übersetzungsfehler melden“. Nur sichtbar, wenn es solche Sprachen gibt.
    /// </summary>
    public bool ShowMachineTranslationNote => _help is not null && _language.Options.Any(o => UiLanguage.IsMachineTranslated(o.Setting));

    public string MachineTranslationNote => AppStrings.Language_MachineTranslated;

    [RelayCommand]
    private void ReportTranslation() => _help?.ReportTranslation();

    /// <summary>Stellt die Sprache sofort um; die App baut danach das Hauptfenster neu auf.</summary>
    [RelayCommand]
    private void ChangeLanguage(string? setting)
    {
        if (setting is null || string.Equals(setting, _language.Setting, StringComparison.OrdinalIgnoreCase))
            return;
        _language.Change(setting);
    }

    /// <summary>Texte, die das ViewModel selbst bildet, nach einem Sprachwechsel neu aufbauen.</summary>
    public void RefreshTexts()
    {
        foreach (var area in Areas)
            area.RefreshTexts();
        UserText = BuildUserText();
        OnPropertyChanged(nameof(LanguageText));
        OnPropertyChanged(nameof(LanguageItems));
    }

    private string BuildUserText()
    {
        var status = _privileges.GetStatus();
        var user = _identity.UserName(WindowsIdentity.GetCurrent().Name);
        return status.IsElevated ? Loc.Format(AppStrings.Shell_UserText_Administrator, ("user", user))
            : status.IsHyperVAdministrator ? Loc.Format(AppStrings.Shell_UserText_HyperVAdministrator, ("user", user))
            : Loc.Format(AppStrings.Shell_UserText_NoRights, ("user", user));
    }

    partial void OnSelectedAreaChanged(IFeatureArea? oldValue, IFeatureArea? newValue)
    {
        oldValue?.Deactivate();
        _ = newValue?.ActivateAsync();
    }
}
