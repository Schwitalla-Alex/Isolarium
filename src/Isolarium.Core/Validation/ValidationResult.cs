namespace Isolarium.Core.Validation;

/// <summary>Ergebnis einer Prüfung: Fehlermeldungen je Eigenschaft.</summary>
public sealed class ValidationResult
{
    private readonly Dictionary<string, List<string>> _errors = new(StringComparer.Ordinal);

    public bool IsValid => _errors.Count == 0;

    public IReadOnlyDictionary<string, List<string>> Errors => _errors;

    public IEnumerable<string> AllMessages => _errors.Values.SelectMany(m => m);

    public IReadOnlyList<string> For(string property) =>
        _errors.TryGetValue(property, out var list) ? list : [];

    public void Add(string property, string message)
    {
        if (!_errors.TryGetValue(property, out var list))
            _errors[property] = list = [];
        list.Add(message);
    }
}
