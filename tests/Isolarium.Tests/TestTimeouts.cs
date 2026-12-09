namespace Isolarium.Tests;

/// <summary>
/// Zeitlimits für Pfadabfragen in Tests. Die Attrappen antworten sofort, die Abfrage läuft aber
/// über <c>Task.Run</c> – Thread-Start und JIT kosten beim ersten Mal bis zu ~50 ms, unter Last
/// (Virenscan nach dem Build, parallele Testklassen) auch mehr. Ein knappes Limit macht Tests
/// deshalb zufällig rot: Ein vorhandener Pfad gilt dann als „nicht erreichbar“.
/// </summary>
internal static class TestTimeouts
{
    /// <summary>Für Tests ohne hängenden Pfad: Das Limit wird nie erreicht und darf nie entscheiden.</summary>
    public static readonly TimeSpan Generous = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Nur für Tests, deren Pfad absichtlich hängt (<see cref="Sandbox.FakePathProbe.Hanging"/>):
    /// Dort ist „nicht erreichbar“ immer richtig, ein kurzes Limit hält den Test schnell.
    /// </summary>
    public static readonly TimeSpan Hanging = TimeSpan.FromMilliseconds(200);
}
