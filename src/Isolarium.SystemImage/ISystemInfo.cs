namespace Isolarium.SystemImage;

/// <summary>Angaben zum Rechner für die Prüfungen; in Tests durch eine Attrappe ersetzt.</summary>
public interface ISystemInfo
{
    string ComputerName { get; }

    /// <summary>Laufwerk mit Windows, z. B. „C:“.</summary>
    string WindowsDrive { get; }

    /// <summary>Alle Volumes des Rechners (auch ohne Laufwerksbuchstaben).</summary>
    IReadOnlyList<VolumeInfo> GetVolumes();

    /// <summary>BitLocker-Zustand eines Laufwerks („C:“). Ohne Administratorrechte lesbar.</summary>
    BitLockerState GetBitLockerState(string driveLetter);

    /// <summary>Angaben zum Laufwerk, auf dem der Zielordner liegt.</summary>
    TargetInfo GetTargetInfo(string folder);

    bool FileExists(string path);

    ElevationKind GetElevationKind();
}

/// <summary>Sucht Disk2vhd und prüft dessen Signatur.</summary>
public interface IDisk2VhdLocator
{
    /// <summary>Pfad zu disk2vhd64.exe bzw. disk2vhd.exe oder null.</summary>
    string? Find();

    /// <summary>Selbst gewählter Pfad (wird gespeichert); null = automatisch suchen.</summary>
    string? CustomPath { get; set; }
}

/// <summary>Prüft Authenticode-Signaturen.</summary>
public interface ISignatureVerifier
{
    SignatureResult Verify(string path);
}
