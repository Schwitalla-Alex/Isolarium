using System.Management.Automation;

namespace Isolarium.HyperV;

internal static class PSObjectExtensions
{
    /// <summary>Liest eine Eigenschaft und wandelt sie in den gewünschten Typ um (Standardwert, wenn leer).</summary>
    public static T? Get<T>(this PSObject obj, string name)
    {
        var value = obj.Properties[name]?.Value;
        if (value is null)
            return default;
        if (value is PSObject ps)
            value = ps.BaseObject;
        if (value is T typed)
            return typed;

        try
        {
            return LanguagePrimitives.ConvertTo<T>(value);
        }
        catch (PSInvalidCastException)
        {
            return default;
        }
    }

    public static string GetString(this PSObject obj, string name) => obj.Get<string>(name) ?? "";

    public static IReadOnlyList<string> GetStringList(this PSObject obj, string name)
    {
        var value = obj.Properties[name]?.Value;
        if (value is PSObject ps)
            value = ps.BaseObject;

        return value switch
        {
            null => [],
            string s => [s],
            System.Collections.IEnumerable items => items.Cast<object?>()
                .Select(i => i is PSObject p ? p.BaseObject?.ToString() : i?.ToString())
                .Where(s => !string.IsNullOrEmpty(s))
                .Select(s => s!)
                .ToList(),
            _ => [value.ToString() ?? ""],
        };
    }

    /// <summary>Liest eine Liste von Objekten (z. B. „@(… [pscustomobject]@{…})“); leer, wenn nicht vorhanden.</summary>
    public static IReadOnlyList<PSObject> GetObjects(this PSObject obj, string name)
    {
        var value = obj.Properties[name]?.Value;
        if (value is PSObject ps && ps.BaseObject is System.Collections.IEnumerable and not string)
            value = ps.BaseObject;
        return value switch
        {
            null => [],
            System.Collections.IEnumerable items and not string => items.Cast<object?>()
                .Where(i => i is not null)
                .Select(i => i as PSObject ?? PSObject.AsPSObject(i!))
                .ToList(),
            PSObject single => [single],
            _ => [PSObject.AsPSObject(value)],
        };
    }
}
