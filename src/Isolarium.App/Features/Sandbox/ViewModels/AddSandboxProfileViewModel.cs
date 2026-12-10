using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Controls;
using Isolarium.App.Resources;
using Isolarium.Core.Checks;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.Sandbox;

namespace Isolarium.App.Features.Sandbox.ViewModels;

/// <summary>
/// Dialog „Vorhandenes Profil hinzufügen (.wsb)“: prüft die gewählte Datei, zeigt das Ergebnis und
/// kopiert sie unverändert in den Profilordner. Das Original wird nur gelesen.
/// </summary>
public sealed partial class AddSandboxProfileViewModel : ObservableObject
{
    private readonly SandboxProfileStore _profiles;
    private readonly IPathProbe _paths;

    public AddSandboxProfileViewModel(SandboxProfileStore profiles, IPathProbe paths, string sourcePath)
    {
        _profiles = profiles;
        _paths = paths;
        SourcePath = sourcePath;
        Name = Path.GetFileNameWithoutExtension(sourcePath);
    }

    /// <summary>Zeitlimit je Pfadabfrage (hängende Netzlaufwerke).</summary>
    public TimeSpan PathTimeout { get; init; } = TimeSpan.FromSeconds(3);

    public string SourcePath { get; }

    public ObservableCollection<CheckItemViewModel> Checks { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    public partial string Name { get; set; }

    partial void OnNameChanged(string value) => NameError = ValidateName(value);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNameError))]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    public partial string? NameError { get; private set; }

    public bool HasNameError => NameError is not null;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial bool IsChecking { get; private set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCommand))]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial WsbImportReport? Report { get; private set; }

    /// <summary>Fehler beim Kopieren (für die Hinweisleiste im Dialog).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string? ErrorMessage { get; private set; }

    public bool HasError => ErrorMessage is not null;

    public string Summary => IsChecking ? AppStrings.AddSandboxProfile_Checking
        : Report is null ? ""
        : Report.HasErrors ? AppStrings.AddSandboxProfile_Unusable
        : Report.Checks.Any(c => c.Status == CheckStatus.Warning)
            ? AppStrings.AddSandboxProfile_Warnings
            : AppStrings.AddSandboxProfile_AllOk;

    /// <summary>Name, unter dem das Profil gespeichert wurde (nach „Hinzufügen“).</summary>
    public string? SavedName { get; private set; }

    public event EventHandler<bool>? CloseRequested;

    private string? ValidateName(string? name) =>
        SandboxProfileStore.ValidateName(name)
        ?? (_profiles.Exists(name!.Trim())
            ? Loc.Format(AppStrings.AddSandboxProfile_NameExists, ("name", name.Trim()))
            : null);

    /// <summary>Datei lesen und prüfen (Pfadabfragen im Hintergrund mit Zeitlimit).</summary>
    public async Task LoadAsync()
    {
        IsChecking = true;
        try
        {
            NameError = ValidateName(Name);
            Report = await Task.Run(Analyze);
        }
        finally
        {
            IsChecking = false;
        }

        Checks.Clear();
        foreach (var check in Report.Checks)
            Checks.Add(new CheckItemViewModel(check));
    }

    private WsbImportReport Analyze()
    {
        string text;
        try
        {
            var info = new FileInfo(SourcePath);
            if (info.Length > WsbImportAnalyzer.MaxFileBytes)
                return Failed(Loc.Format(AppStrings.AddSandboxProfile_TooLarge, ("size", DisplayFormat.Bytes(info.Length))));
            text = File.ReadAllText(SourcePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Failed(Loc.Format(AppStrings.AddSandboxProfile_Unreadable, ("error", ex.Message)));
        }

        return WsbImportAnalyzer.Analyze(text, ProbePath);
    }

    private static WsbImportReport Failed(string message) =>
        new(null, [new CheckResult(AppStrings.AddSandboxProfile_File, CheckStatus.Error, message)], null);

    private PathState ProbePath(string path)
    {
        var query = Task.Run(() => _paths.DirectoryExists(path) || _paths.FileExists(path));
        try
        {
            return !query.Wait(PathTimeout) ? PathState.Unreachable
                : query.Result ? PathState.Exists
                : PathState.Missing;
        }
        catch (AggregateException)
        {
            return PathState.Missing;
        }
    }

    private bool CanAdd() => !IsChecking && Report is { HasErrors: false } && NameError is null;

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void Add()
    {
        NameError = ValidateName(Name); // inzwischen angelegt?
        if (NameError is not null)
            return;
        try
        {
            _profiles.Import(SourcePath, Name.Trim());
            SavedName = Name.Trim();
            CloseRequested?.Invoke(this, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            ErrorMessage = Loc.Format(AppStrings.AddSandboxProfile_CreateFailed, ("error", ex.Message));
        }
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(this, false);
}
