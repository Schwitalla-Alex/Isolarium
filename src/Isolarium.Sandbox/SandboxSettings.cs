namespace Isolarium.Sandbox;

/// <summary>Einstellungen für eine Windows Sandbox.</summary>
public sealed record SandboxSettings
{
    public const int DefaultMemoryMB = 4096;

    /// <summary>Freigaben; jede erscheint als Ordner auf dem Desktop der Sandbox.</summary>
    public IReadOnlyList<SandboxShare> Shares { get; init; } = [];

    /// <summary>Internetzugang der Sandbox (Vorgabe: an).</summary>
    public bool Networking { get; init; } = true;

    public int MemoryMB { get; init; } = DefaultMemoryMB;

    /// <summary>Gemeinsame Zwischenablage mit diesem Rechner (Vorgabe: an, wie bei Windows).</summary>
    public bool Clipboard { get; init; } = true;

    /// <summary>Drucker dieses Rechners in der Sandbox (Vorgabe: aus).</summary>
    public bool Printer { get; init; }

    /// <summary>Mikrofon (Vorgabe: aus).</summary>
    public bool Microphone { get; init; }

    /// <summary>Kamera (Vorgabe: aus).</summary>
    public bool Camera { get; init; }

    /// <summary>Grafikkarte mitbenutzen (vGPU, Vorgabe: aus – dann Software-Grafik).</summary>
    public bool VGpu { get; init; }

    /// <summary>Befehl nach der Anmeldung; leer = ersten freigegebenen Ordner im Explorer öffnen.</summary>
    public string? LogonCommand { get; init; }

    /// <summary>Gleichheit mit Vergleich der Freigaben-Inhalte (für Tests und „geändert?“).</summary>
    public bool Equals(SandboxSettings? other) =>
        other is not null
        && Shares.SequenceEqual(other.Shares)
        && Networking == other.Networking && MemoryMB == other.MemoryMB
        && Clipboard == other.Clipboard && Printer == other.Printer
        && Microphone == other.Microphone && Camera == other.Camera && VGpu == other.VGpu
        && string.Equals(LogonCommand ?? "", other.LogonCommand ?? "", StringComparison.Ordinal);

    public override int GetHashCode() => HashCode.Combine(Shares.Count, Networking, MemoryMB, Clipboard, Printer, Microphone, Camera, VGpu);
}
