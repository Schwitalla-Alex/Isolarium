namespace Isolarium.Core.Models;

/// <summary>Ein virtueller Switch.</summary>
public sealed record VirtualSwitchInfo(Guid Id, string Name, string SwitchType)
{
    /// <summary>Deutsche Bezeichnung des Switch-Typs.</summary>
    public string SwitchTypeText => SwitchType switch
    {
        "External" => "Extern",
        "Internal" => "Intern",
        "Private" => "Privat",
        _ => SwitchType,
    };

    public string DisplayName => $"{Name} ({SwitchTypeText})";
}
