using Isolarium.Core.Localization;
using Isolarium.Core.Resources;

namespace Isolarium.Core.Models;

/// <summary>Ein virtueller Switch.</summary>
public sealed record VirtualSwitchInfo(Guid Id, string Name, string SwitchType)
{
    /// <summary>Bezeichnung des Switch-Typs in der Oberflächensprache.</summary>
    public string SwitchTypeText => SwitchType switch
    {
        "External" => CoreStrings.SwitchType_External,
        "Internal" => CoreStrings.SwitchType_Internal,
        "Private" => CoreStrings.SwitchType_Private,
        _ => SwitchType,
    };

    public string DisplayName => Loc.Format(CoreStrings.Switch_DisplayName, ("name", Name), ("type", SwitchTypeText));
}
