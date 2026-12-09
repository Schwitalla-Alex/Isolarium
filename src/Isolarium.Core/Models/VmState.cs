namespace Isolarium.Core.Models;

/// <summary>Betriebszustand einer virtuellen Maschine (vereinfachte Abbildung von Hyper-V "VMState").</summary>
public enum VmState
{
    Unknown,
    Off,
    Running,
    Paused,
    Saved,
    Starting,
    Stopping,
    Saving,
    Pausing,
    Resuming,
    Other,
}

public static class VmStateExtensions
{
    /// <summary>Wandelt den Text aus Hyper-V (z. B. "Running", "RunningCritical") in <see cref="VmState"/> um.</summary>
    public static VmState Parse(string? hyperVState)
    {
        if (string.IsNullOrWhiteSpace(hyperVState))
            return VmState.Unknown;

        // Hyper-V kennt zusätzlich Varianten wie "RunningCritical" oder "OffCritical".
        var text = hyperVState.Trim();
        if (text.EndsWith("Critical", StringComparison.OrdinalIgnoreCase))
            text = text[..^"Critical".Length];

        return Enum.TryParse<VmState>(text, ignoreCase: true, out var state) ? state : VmState.Other;
    }

    /// <summary>Deutsche Bezeichnung für die Oberfläche.</summary>
    public static string ToDisplayText(this VmState state) => state switch
    {
        VmState.Off => "Aus",
        VmState.Running => "Wird ausgeführt",
        VmState.Paused => "Angehalten",
        VmState.Saved => "Gespeichert",
        VmState.Starting => "Wird gestartet",
        VmState.Stopping => "Wird beendet",
        VmState.Saving => "Wird gespeichert",
        VmState.Pausing => "Wird angehalten",
        VmState.Resuming => "Wird fortgesetzt",
        VmState.Other => "Sonstiger Zustand",
        _ => "Unbekannt",
    };

    /// <summary>True, wenn sich der Zustand gerade ändert (Übergangszustand).</summary>
    public static bool IsTransitional(this VmState state) =>
        state is VmState.Starting or VmState.Stopping or VmState.Saving or VmState.Pausing or VmState.Resuming;

    public static bool CanStart(this VmState state) => state is VmState.Off or VmState.Saved;
    public static bool CanShutDown(this VmState state) => state is VmState.Running;
    public static bool CanTurnOff(this VmState state) => state is VmState.Running or VmState.Paused;
    public static bool CanPause(this VmState state) => state is VmState.Running;
    public static bool CanResume(this VmState state) => state is VmState.Paused;
}
