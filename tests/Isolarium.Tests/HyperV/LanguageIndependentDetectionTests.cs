using System.IO;
using Isolarium.App.Features.Migration.ViewModels;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.HyperV;
using Isolarium.Tests.Localization;

namespace Isolarium.Tests.HyperV;

/// <summary>
/// Erkennung von Fehlern unabhängig von der Sprache von Windows: zuerst über Kennungen und Codes,
/// als Rückfall über deutsche UND englische Meldungstexte.
/// </summary>
public class LanguageIndependentDetectionTests
{
    private static string Reason(string? category = "NotSpecified", string? message = "", string? errorId = null,
        long[]? codes = null, string? type = "VirtualizationException") =>
        HyperVErrorTranslator.GetReason(new PowerShellErrorInfo(category, type, message, null, errorId, codes));

    // ---------- Zugriff verweigert ----------

    [Theory]
    [InlineData("AccessDenied", null)]
    [InlineData(null, 32769L)]                 // Hyper-V-Auftrag: Access Denied
    [InlineData(null, -2147024891L)]           // HRESULT 0x80070005 (als int)
    [InlineData(null, 0x80070005L)]            // HRESULT 0x80070005 (als uint)
    [InlineData(null, 5L)]                     // Win32 ERROR_ACCESS_DENIED
    public void ZugriffVerweigert_UeberKennungOderCode(string? errorId, long? code) =>
        Assert.Equal(HyperVErrorTranslator.AccessDenied,
            Reason(message: "Text in einer fremden Sprache", errorId: errorId, codes: code is { } c ? [c] : null));

    [Fact]
    public void ZugriffVerweigert_UeberKategorie() =>
        Assert.Equal(HyperVErrorTranslator.AccessDenied, Reason("PermissionDenied", "Toegang geweigerd"));

    [Theory]
    [InlineData("Allgemeiner Zugriff verweigert-Fehler.")]
    [InlineData("General access denied error.")]
    [InlineData("Access is denied.")]
    [InlineData("Sie verfügen nicht über die erforderliche Berechtigung.")]
    [InlineData("You do not have the required permission to complete this task.")]
    [InlineData("Accès refusé (0x80070005).")]  // fremde Sprache, aber HRESULT im Text
    public void ZugriffVerweigert_RueckfallUeberText(string message) =>
        Assert.Equal(HyperVErrorTranslator.AccessDenied, Reason(message: message));

    // ---------- zu wenig Arbeitsspeicher ----------

    [Theory]
    [InlineData("OutOfMemory", null)]
    [InlineData(null, 32778L)]
    [InlineData(null, 0x8007000EL)]
    [InlineData(null, 0x800705AAL)]
    [InlineData(null, 1450L)]
    public void Arbeitsspeicher_UeberKennungOderCode(string? errorId, long? code) =>
        Assert.Equal(HyperVErrorTranslator.NotEnoughMemory,
            Reason(message: "x", errorId: errorId, codes: code is { } c ? [c] : null));

    [Theory]
    [InlineData("'X' konnte nicht initialisiert werden. Nicht genügend Arbeitsspeicher im System.")]
    [InlineData("'X' could not initialize. Not enough memory in the system to start the virtual machine.")]
    [InlineData("Nicht genügend Systemressourcen, um den angeforderten Dienst auszuführen.")]
    [InlineData("Insufficient system resources exist to complete the requested service.")]
    public void Arbeitsspeicher_RueckfallUeberText(string message) =>
        Assert.Equal(HyperVErrorTranslator.NotEnoughMemory, Reason("InvalidOperation", message));

    // ---------- nicht gefunden ----------

    [Theory]
    [InlineData("ObjectNotFound", null)]
    [InlineData("NotSpecified", "ObjectNotFound")]
    public void NichtGefunden_UeberKategorieOderKennung(string category, string? errorId) =>
        Assert.Equal(HyperVErrorTranslator.NotFound, Reason(category, "Hyper-V hat keinen virtuellen Computer gefunden.", errorId));

    // ---------- existiert bereits ----------

    [Theory]
    [InlineData(0x800700B7L)]
    [InlineData(0x80070050L)]
    [InlineData(183L)]
    public void ExistiertBereits_UeberCode(long code) =>
        Assert.Equal(HyperVErrorTranslator.AlreadyExists, Reason(message: "x", codes: [code]));

    [Fact]
    public void ExistiertBereits_UeberKategorie() =>
        Assert.Equal(HyperVErrorTranslator.AlreadyExists, Reason("ResourceExists", "x"));

    [Theory]
    [InlineData("Die Datei ist bereits vorhanden.")]
    [InlineData("The file already exists.")]
    public void ExistiertBereits_RueckfallUeberText(string message) =>
        Assert.Equal(HyperVErrorTranslator.AlreadyExists, Reason("InvalidArgument", message));

    // ---------- ungültiger Zustand ----------

    [Theory]
    [InlineData("InvalidState", null)]
    [InlineData(null, 32775L)]
    public void FalscherZustand_UeberKennungOderCode(string? errorId, long? code) =>
        Assert.Equal(HyperVErrorTranslator.InvalidState,
            Reason("InvalidOperation", "x", errorId, code is { } c ? [c] : null));

    [Theory]
    [InlineData("Der Vorgang kann im aktuellen Zustand nicht ausgeführt werden.")]
    [InlineData("The operation cannot be performed while the object is in its current state.")]
    public void FalscherZustand_RueckfallUeberText(string message) =>
        Assert.Equal(HyperVErrorTranslator.InvalidState, Reason("InvalidOperation", message));

    // ---------- Integrationsdienst ----------

    [Theory]
    [InlineData("Der virtuelle Computer führt den Integrationsdienst zum Herunterfahren nicht aus.")]
    [InlineData("The virtual machine is not running the shutdown integration service.")]
    public void Integrationsdienst_RueckfallUeberText(string message) =>
        Assert.Equal(HyperVErrorTranslator.NoShutdownService, Reason("InvalidOperation", message));

    // ---------- eigene Kennungen der Skripte ----------

    [Fact]
    public void Skript_VmNichtGefunden() =>
        Assert.Equal("Die VM wurde nicht gefunden. Möglicherweise wurde sie inzwischen gelöscht.",
            Reason("ObjectNotFound", "6d0e0a8f-1c55-4d3a-9b7e-2b1f9a0c7e11", HyperVErrorTranslator.ScriptErrors.VmNotFound, type: "WriteErrorException"));

    [Fact]
    public void Skript_CheckpointNichtGefunden() =>
        Assert.StartsWith("Der Checkpoint wurde nicht gefunden.",
            Reason("ObjectNotFound", "42", HyperVErrorTranslator.ScriptErrors.CheckpointNotFound, type: "WriteErrorException"));

    [Fact]
    public void Skript_KeinIntegrationsdienst() =>
        Assert.Equal(HyperVErrorTranslator.NoShutdownService,
            Reason("InvalidOperation", "ShutdownIntegrationService", HyperVErrorTranslator.ScriptErrors.NoShutdownService, type: "WriteErrorException"));

    [Fact]
    public void Skript_DateiGibtEsSchon_NenntDenPfad() =>
        Assert.Equal("Die Datei „D:\\VMs\\a.vhdx“ gibt es schon.",
            Reason("ResourceExists", "D:\\VMs\\a.vhdx", HyperVErrorTranslator.ScriptErrors.FileExists, type: "WriteErrorException"));

    [Fact]
    public void Skript_ImportNichtMoeglich_ListetProbleme()
    {
        var reason = Reason("InvalidOperation", "40010: Problem A\r\n13000: Problem B",
            HyperVErrorTranslator.ScriptErrors.ImportIncompatible, type: "WriteErrorException");
        Assert.StartsWith("Hyper-V kann die VM so nicht importieren. Gemeldete Probleme:" + Environment.NewLine, reason);
        Assert.Contains("40010: Problem A", reason);
    }

    [Fact]
    public void Skript_ImportNichtMoeglich_Englisch()
    {
        using var _ = new CultureScope("en");
        Assert.StartsWith("Hyper-V cannot import the virtual machine like this.",
            Reason("InvalidOperation", "1: x", HyperVErrorTranslator.ScriptErrors.ImportIncompatible));
    }

    [Fact]
    public void Skript_Kennung_HatVorrangVorText() =>
        // Die Meldung enthält nur Daten (hier zufällig ein Wort, das sonst auf „Zugriff verweigert“ deuten würde).
        Assert.Equal("Die Datei „Access is denied“ gibt es schon.",
            Reason("ResourceExists", "Access is denied", HyperVErrorTranslator.ScriptErrors.FileExists));

    [Fact]
    public void Skripte_EnthaltenKeineDeutschenMeldungen()
    {
        var source = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "src", "Isolarium.HyperV", "HyperVScripts.cs"));
        foreach (var line in source.Split('\n').Where(l => l.Contains("Write-Error", StringComparison.Ordinal)))
        {
            Assert.Contains("-ErrorId Hvm.", line);
            Assert.DoesNotMatch("[äöüÄÖÜß]", line);
        }
    }

    // ---------- FullyQualifiedErrorId und Codes ----------

    [Theory]
    [InlineData("InvalidState,Microsoft.HyperV.PowerShell.Commands.StartVM", "InvalidState")]
    [InlineData("Hvm.VmNotFound,Get-HvmVm", "Hvm.VmNotFound")]
    [InlineData("Hvm.VmNotFound", "Hvm.VmNotFound")]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void ErrorIdOf(string? fullyQualified, string? expected) =>
        Assert.Equal(expected, HyperVErrorTranslator.ErrorIdOf(fullyQualified));

    private sealed class JobFailedException(long errorCode, Exception? inner = null) : Exception("Auftrag fehlgeschlagen", inner)
    {
        public long ErrorCode { get; } = errorCode;
    }

    private sealed class Win32LikeException(int nativeErrorCode) : Exception("x")
    {
        public int NativeErrorCode { get; } = nativeErrorCode;
    }

    [Fact]
    public void CollectCodes_LiestErrorCodeNativeErrorCodeUndHResult()
    {
        var inner = new Win32LikeException(5) { HResult = unchecked((int)0x80070005) };
        var codes = PowerShellRunner.CollectCodes(new JobFailedException(32778, inner));

        Assert.Contains(32778L, codes);
        Assert.Contains(5L, codes);
        Assert.Contains(unchecked((long)(int)0x80070005), codes);
    }

    [Fact]
    public void CollectCodes_IgnoriertAllgemeinesHResult() =>
        Assert.Empty(PowerShellRunner.CollectCodes(new Exception("allgemein")));

    // ---------- Ereignisse ----------

    [Theory]
    [InlineData("Zugriff verweigert . (0x80070005)")]
    [InlineData("Access denied. (0x80070005)")]
    [InlineData("Toegang geweigerd (0x80070005)")]
    public void Ereignisse_ZugriffVerweigert(string eventMessage) =>
        Assert.Equal(HyperVErrorTranslator.FileAccessDenied,
            HyperVErrorTranslator.GetReason(new PowerShellErrorInfo("NotSpecified", "VirtualizationException", "Allgemein"), [eventMessage]));

    [Theory]
    [InlineData("Nicht genügend Arbeitsspeicher.")]
    [InlineData("Not enough memory in the system.")]
    [InlineData("Onvoldoende geheugen (0x8007000E)")]
    public void Ereignisse_Arbeitsspeicher(string eventMessage) =>
        Assert.Equal(HyperVErrorTranslator.NotEnoughMemory,
            HyperVErrorTranslator.GetReason(new PowerShellErrorInfo("NotSpecified", "VirtualizationException", "Allgemein"), [eventMessage]));

    [Fact]
    public void Enrich_UebernimmtEreignisnummern()
    {
        var original = HyperVErrorTranslator.Translate("Kontext.", new PowerShellErrorInfo("NotSpecified", "X", "Allgemein"));
        var enriched = HyperVErrorTranslator.Enrich(original,
        [
            new HyperVEventEntry(DateTime.Now, 18072, "Error", "VMMS-Admin", "beliebiger Text"),
            new HyperVEventEntry(DateTime.Now, 18072, "Error", "VMMS-Admin", "beliebiger Text"),
        ]);
        Assert.Equal([18072], enriched.EventIds);
    }

    // ---------- doppelte VM-Kennung beim Import ----------

    [Fact]
    public void DoppelteId_UeberEreignis18072_OhneText() =>
        Assert.True(ImportVmViewModel.IsDuplicateIdError(
            new HyperVException("Fout bij het maken van de virtuele machine.") { EventIds = [18072] }));

    [Theory]
    [InlineData("…, da bereits ein virtueller Computer mit diesem Bezeichner vorhanden ist.")]
    [InlineData("…because a virtual machine with this identifier already exists.")]
    public void DoppelteId_RueckfallUeberText(string message) =>
        Assert.True(ImportVmViewModel.IsDuplicateIdError(new HyperVException(message)));

    [Fact]
    public void DoppelteId_AndereEreignisse_Nein() =>
        Assert.False(ImportVmViewModel.IsDuplicateIdError(new HyperVException("x") { EventIds = [13000] }));

    // ---------- „Neuer Ordner“ im Ordnerdialog ----------

    [Theory]
    [InlineData("Nieuwe map", "Nieuwe map", true)]
    [InlineData("Nieuwe map", "Nieuwe map (3)", true)]
    [InlineData("Nouveau dossier", "nouveau dossier", true)]
    [InlineData("Nieuwe map", "Neuer Ordner", true)]        // Rückfall Deutsch
    [InlineData("Nieuwe map", "New folder (2)", true)]      // Rückfall Englisch
    [InlineData(null, "Neuer Ordner (12)", true)]
    [InlineData(null, "New folder", true)]
    [InlineData("Nieuwe map", "Nieuwe mappen", false)]
    [InlineData("Nieuwe map", "Projekte", false)]
    [InlineData("a.b(c)", "a.b(c)", true)]                  // Sonderzeichen werden maskiert
    [InlineData("a.b(c)", "axb(c)", false)]
    public void NeuerOrdner_NameAusWindowsUndRueckfall(string? windowsName, string folder, bool expected) =>
        Assert.Equal(expected, PickedFolderResolver.BuildNewFolderPattern(windowsName).IsMatch(folder));
}
