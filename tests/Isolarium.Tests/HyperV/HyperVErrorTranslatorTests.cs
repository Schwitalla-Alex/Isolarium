using Isolarium.HyperV;

namespace Isolarium.Tests.HyperV;

public class HyperVErrorTranslatorTests
{
    private static string Reason(string? category, string? type, string? message) =>
        HyperVErrorTranslator.GetReason(new PowerShellErrorInfo(category, type, message));

    [Fact]
    public void FehlendesModul() =>
        Assert.Equal(HyperVErrorTranslator.ModuleMissing, Reason("ObjectNotFound", "CommandNotFoundException", "Get-VM is not recognized"));

    [Theory]
    [InlineData("PermissionDenied", "irgendwas")]
    [InlineData("NotSpecified", "Allgemeiner Zugriff verweigert-Fehler (0x80070005).")]
    [InlineData("InvalidOperation", "You do not have the required permission to complete this task.")]
    public void ZugriffVerweigert(string category, string message) =>
        Assert.Equal(HyperVErrorTranslator.AccessDenied, Reason(category, "VirtualizationException", message));

    [Fact]
    public void HerunterfahrenOhneIntegrationsdienst() =>
        Assert.Equal(HyperVErrorTranslator.NoShutdownService,
            Reason("InvalidOperation", "VirtualizationException", "The virtual machine is not running the shutdown integration service."));

    [Fact]
    public void ZuWenigArbeitsspeicher() =>
        Assert.Equal(HyperVErrorTranslator.NotEnoughMemory,
            Reason("InvalidOperation", "VirtualizationException", "'X' konnte nicht initialisiert werden. Nicht genügend Arbeitsspeicher im System."));

    [Fact]
    public void NichtGefunden() =>
        Assert.Equal(HyperVErrorTranslator.NotFound, Reason("ObjectNotFound", "WriteErrorException", "nicht gefunden"));

    [Fact]
    public void ExistiertBereits() =>
        Assert.Equal(HyperVErrorTranslator.AlreadyExists, Reason("InvalidArgument", "VirtualizationException", "The file already exists."));

    [Fact]
    public void FalscherZustand() =>
        Assert.Equal(HyperVErrorTranslator.InvalidState,
            Reason("InvalidOperation", "VirtualizationException", "Der Vorgang kann im aktuellen Zustand nicht ausgeführt werden."));

    [Fact]
    public void Unbekannt_ZeigtOriginalmeldung() =>
        Assert.Equal("Hyper-V meldet: Etwas Seltsames", Reason("NotSpecified", "Exception", "  Etwas Seltsames "));

    [Fact]
    public void Ereignisse_ZugriffVerweigert_BeiAllgemeinerMeldung()
    {
        var reason = HyperVErrorTranslator.GetReason(
            new PowerShellErrorInfo("NotSpecified", "VirtualizationException", "Fehler beim Erstellen eines neuen virtuellen Computers."),
            ["Der Benutzer \"X\" konnte unter \"C:\\…\" keinen externen Konfigurationsspeicher erstellen: Zugriff verweigert . (0x80070005)"]);
        Assert.Equal(HyperVErrorTranslator.FileAccessDenied, reason);
    }

    [Fact]
    public void Ereignisse_OhneBekanntesMuster_ZeigenErstesEreignis()
    {
        var reason = HyperVErrorTranslator.GetReason(
            new PowerShellErrorInfo("NotSpecified", "VirtualizationException", "Allgemein"),
            ["Erste Ursache", "Folgefehler"]);
        Assert.Equal("Hyper-V meldet: Erste Ursache", reason);
    }

    [Fact]
    public void Ereignisse_EindeutigeMeldungHatVorrang()
    {
        var reason = HyperVErrorTranslator.GetReason(
            new PowerShellErrorInfo("ObjectNotFound", "WriteErrorException", "nicht gefunden"),
            ["Zugriff verweigert (0x80070005)"]);
        Assert.Equal(HyperVErrorTranslator.NotFound, reason);
    }

    [Fact]
    public void Enrich_HaengtEreignisseAnDieDetailsAn()
    {
        var original = HyperVErrorTranslator.Translate("Die VM konnte nicht angelegt werden.",
            new PowerShellErrorInfo("NotSpecified", "VirtualizationException", "Allgemein", "Fehler-ID: OperationFailed"));

        var enriched = HyperVErrorTranslator.Enrich(original,
            [new HyperVEventEntry(new DateTime(2026, 12, 8, 10, 47, 43), 13000, "Fehler", "VMMS-Admin", "Zugriff verweigert (0x80070005)")]);

        Assert.StartsWith("Die VM konnte nicht angelegt werden. Hyper-V wurde der Zugriff", enriched.Message);
        Assert.Contains("Fehler-ID: OperationFailed", enriched.TechnicalDetails);
        Assert.Contains("10:47:43", enriched.TechnicalDetails);
        Assert.Contains("13000", enriched.TechnicalDetails);
    }

    [Fact]
    public void Enrich_OhneEreignisse_BleibtUnveraendert()
    {
        var original = HyperVErrorTranslator.Translate("Kontext.", new PowerShellErrorInfo("NotSpecified", "X", "Text"));
        Assert.Same(original, HyperVErrorTranslator.Enrich(original, []));
    }

    [Fact]
    public void Translate_SetztKontextUndTechnischeDetails()
    {
        var ex = HyperVErrorTranslator.Translate("Die VM konnte nicht gestartet werden.",
            new PowerShellErrorInfo("ObjectNotFound", "WriteErrorException", "Original"));

        Assert.StartsWith("Die VM konnte nicht gestartet werden. ", ex.Message);
        Assert.Equal("Original", ex.TechnicalDetails);
    }
}
