using Isolarium.App.Resources;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.Core.Models;

namespace Isolarium.App.Features.HyperV.ViewModels;

/// <summary>Ein Eintrag der Checkpoint-Liste (als eingerückter Baum dargestellt).</summary>
public sealed class CheckpointItemViewModel(CheckpointInfo info, int depth, bool isCurrent)
{
    public CheckpointInfo Info { get; } = info;
    public Guid Id => Info.Id;
    public string Name => Info.Name;
    public string CreationTimeText => DisplayFormat.DateTime(Info.CreationTime);

    public string TypeText => Info.CheckpointType switch
    {
        "Standard" => AppStrings.Checkpoint_Type_Standard,
        "Recovery" or "Production" => AppStrings.Checkpoint_Type_Production,
        null or "" => "",
        var other => other,
    };

    /// <summary>Tiefe im Checkpoint-Baum (für die Einrückung).</summary>
    public int Depth { get; } = depth;

    public System.Windows.Thickness Indent => new(Depth * 16, 0, 0, 0);

    /// <summary>True, wenn der aktuelle Zustand der VM auf diesem Checkpoint aufbaut.</summary>
    public bool IsCurrent { get; } = isCurrent;

    /// <summary>Name für Bedienungshilfen: Name, Zeitpunkt und ob die VM darauf aufbaut.</summary>
    public string AccessibleName =>
        Loc.Format(IsCurrent ? AppStrings.Checkpoint_AccessibleNameCurrent : AppStrings.Checkpoint_AccessibleName,
            ("name", Name), ("time", CreationTimeText));

    public override string ToString() => AccessibleName;

    /// <summary>Ordnet Checkpoints als Baum (Eltern vor Kindern, Geschwister nach Datum).</summary>
    public static IReadOnlyList<CheckpointItemViewModel> BuildTree(IEnumerable<CheckpointInfo> checkpoints, Guid? currentId)
    {
        var all = checkpoints.ToList();
        var ids = all.Select(c => c.Id).ToHashSet();
        var children = all
            .GroupBy(c => c.ParentCheckpointId is { } p && ids.Contains(p) ? p : Guid.Empty)
            .ToDictionary(g => g.Key, g => g.OrderBy(c => c.CreationTime).ToList());

        var result = new List<CheckpointItemViewModel>(all.Count);
        void Add(Guid parent, int depth)
        {
            if (!children.TryGetValue(parent, out var list))
                return;
            foreach (var c in list)
            {
                result.Add(new CheckpointItemViewModel(c, depth, c.Id == currentId));
                Add(c.Id, depth + 1);
            }
        }

        Add(Guid.Empty, 0);
        return result;
    }
}
