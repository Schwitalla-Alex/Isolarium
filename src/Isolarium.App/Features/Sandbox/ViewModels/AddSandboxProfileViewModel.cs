using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Controls;
using Isolarium.Core.Checks;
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

    public string Summary => IsChecking ? "Wird geprüft …"
        : Report is null ? ""
        : Report.HasErrors ? "Die Datei lässt sich nicht als Profil verwenden."
        : Report.Checks.Any(c => c.Status == CheckStatus.Warning)
            ? "Hinzufügen ist möglich – bitte die Warnungen beachten."
            : "Alles in Ordnung.";

    /// <summary>Name, unter dem das Profil gespeichert wurde (nach „Hinzufügen“).</summary>
    public string? SavedName { get; private set; }

    public event EventHandler<bool>? CloseRequested;

    private string? ValidateName(string? name) =>
        SandboxProfileStore.ValidateName(name)
        ?? (_profiles.Exists(name!.Trim())
            ? $"Es gibt schon ein Profil „{name.Trim()}“. Bitte einen anderen Namen eingeben."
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
                return Failed($"Die Datei ist mit {Core.Formatting.DisplayFormat.Bytes(info.Length)} viel zu groß für eine .wsb-Datei.");
            text = File.ReadAllText(SourcePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Failed($"Die Datei lässt sich nicht lesen: {ex.Message}");
        }

        return WsbImportAnalyzer.Analyze(text, ProbePath);
    }

    private static WsbImportReport Failed(string message) =>
        new(null, [new CheckResult("Datei", CheckStatus.Error, message)], null);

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
            ErrorMessage = $"Das Profil konnte nicht angelegt werden: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(this, false);
}
