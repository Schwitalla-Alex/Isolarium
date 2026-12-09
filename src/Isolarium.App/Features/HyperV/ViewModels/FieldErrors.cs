using System.ComponentModel;

namespace Isolarium.App.Features.HyperV.ViewModels;

/// <summary>
/// Fehlermeldungen je Eingabefeld, bindbar per Indexer: <c>{Binding Errors[Name]}</c>.
/// </summary>
public sealed class FieldErrors : INotifyPropertyChanged
{
    private Dictionary<string, string> _errors = new(StringComparer.Ordinal);

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Erste Meldung zum Feld oder null.</summary>
    public string? this[string field] => _errors.GetValueOrDefault(field);

    public bool Any => _errors.Count > 0;

    public IEnumerable<string> Messages => _errors.Values;

    public void Set(IReadOnlyDictionary<string, string> errors)
    {
        _errors = new Dictionary<string, string>(errors, StringComparer.Ordinal);
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Any)));
    }
}
