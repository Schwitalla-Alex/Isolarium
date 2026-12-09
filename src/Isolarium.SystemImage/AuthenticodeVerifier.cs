using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace Isolarium.SystemImage;

/// <summary>
/// Prüft, ob eine Programmdatei gültig von Microsoft signiert ist (Authenticode, eingebettete Signatur):
/// WinVerifyTrust muss die Signatur als gültig und vertrauenswürdig bestätigen, der Signierer muss
/// „Microsoft Corporation“ sein und die Kette bei einer Microsoft-Stammzertifizierungsstelle enden.
/// </summary>
public sealed class AuthenticodeVerifier : ISignatureVerifier
{
    public SignatureResult Verify(string path)
    {
        if (!File.Exists(path))
            return new(false, "Die Datei gibt es nicht.");
        if (new FileInfo(path).Length == 0)
            return new(false, "Die Datei ist leer bzw. nur ein Verweis (App-Alias) und lässt sich nicht prüfen. Bitte den Pfad der eigentlichen Programmdatei angeben.");

        var trust = WinVerifyTrustFile(path);
        if (trust != 0)
            return new(false, $"Die Datei hat keine gültige Signatur ({DescribeTrustError(trust)}).");

        X509Certificate2 signer;
        try
        {
#pragma warning disable SYSLIB0057 // Signierzertifikat aus der Datei lesen – dafür gibt es keinen Ersatz im X509CertificateLoader.
            signer = new X509Certificate2(X509Certificate.CreateFromSignedFile(path));
#pragma warning restore SYSLIB0057
        }
        catch (System.Security.Cryptography.CryptographicException ex)
        {
            return new(false, "Das Signierzertifikat ließ sich nicht lesen: " + ex.Message);
        }

        using (signer)
        {
            var commonName = signer.GetNameInfo(X509NameType.SimpleName, false);
            var organization = GetOrganization(signer.Subject) ?? commonName;
            var isMicrosoftSigner = organization == "Microsoft Corporation";

            using var chain = new X509Chain();
            chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
            chain.Build(signer);
            var root = chain.ChainElements.Count > 0 ? chain.ChainElements[^1].Certificate.Subject : "";
            var isMicrosoftRoot = root.Contains("Microsoft Root", StringComparison.OrdinalIgnoreCase);

            if (!isMicrosoftSigner || !isMicrosoftRoot)
                return new(false, $"Die Datei ist signiert, aber nicht von Microsoft (Signierer: {organization}).", organization);

            return new(true, $"Gültig signiert von {organization} ({commonName}).", organization);
        }
    }

    /// <summary>Wert „O=…“ aus einem Zertifikatsnamen.</summary>
    public static string? GetOrganization(string subject)
    {
        foreach (var part in new X500DistinguishedName(subject).Decode(X500DistinguishedNameFlags.UseNewLines).Split('\n'))
        {
            var p = part.Trim();
            if (p.StartsWith("O=", StringComparison.Ordinal))
                return p[2..].Trim('"');
        }

        return null;
    }

    private static string DescribeTrustError(int code) => unchecked((uint)code) switch
    {
        0x800B0100 => "keine Signatur vorhanden",
        0x80096010 => "Datei wurde nach dem Signieren verändert",
        0x800B0109 => "Stammzertifikat nicht vertrauenswürdig",
        0x800B0101 => "Zertifikat abgelaufen",
        0x800B010C => "Zertifikat wurde gesperrt",
        0x800B0111 => "Signierer ist ausdrücklich nicht vertrauenswürdig",
        var c => $"Code 0x{c:X8}",
    };

    // ------------------------------------------------------------------ WinVerifyTrust

    private static readonly Guid GenericVerifyV2 = new("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");

    private const uint WtdUiNone = 2;
    private const uint WtdRevokeNone = 0;
    private const uint WtdChoiceFile = 1;
    private const uint WtdStateActionVerify = 1;
    private const uint WtdStateActionClose = 2;
    private const uint WtdCacheOnlyUrlRetrieval = 0x1000;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WinTrustFileInfo
    {
        public uint CbStruct;
        public IntPtr FilePath;
        public IntPtr File;
        public IntPtr KnownSubject;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WinTrustData
    {
        public uint CbStruct;
        public IntPtr PolicyCallbackData;
        public IntPtr SipClientData;
        public uint UiChoice;
        public uint RevocationChecks;
        public uint UnionChoice;
        public IntPtr FileInfo;
        public uint StateAction;
        public IntPtr StateData;
        public IntPtr UrlReference;
        public uint ProvFlags;
        public uint UiContext;
        public IntPtr SignatureSettings;
    }

    [DllImport("wintrust.dll", CharSet = CharSet.Unicode)]
    private static extern int WinVerifyTrust(IntPtr hwnd, [MarshalAs(UnmanagedType.LPStruct)] Guid actionId, ref WinTrustData data);

    private static int WinVerifyTrustFile(string path)
    {
        var pathPtr = Marshal.StringToHGlobalUni(path);
        var fileInfo = new WinTrustFileInfo { CbStruct = (uint)Marshal.SizeOf<WinTrustFileInfo>(), FilePath = pathPtr };
        var fileInfoPtr = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustFileInfo>());
        try
        {
            Marshal.StructureToPtr(fileInfo, fileInfoPtr, false);
            var data = new WinTrustData
            {
                CbStruct = (uint)Marshal.SizeOf<WinTrustData>(),
                UiChoice = WtdUiNone,
                RevocationChecks = WtdRevokeNone,
                UnionChoice = WtdChoiceFile,
                FileInfo = fileInfoPtr,
                StateAction = WtdStateActionVerify,
                ProvFlags = WtdCacheOnlyUrlRetrieval,
            };
            var result = WinVerifyTrust(IntPtr.Zero, GenericVerifyV2, ref data);

            data.StateAction = WtdStateActionClose;
            WinVerifyTrust(IntPtr.Zero, GenericVerifyV2, ref data);
            return result;
        }
        finally
        {
            Marshal.FreeHGlobal(fileInfoPtr);
            Marshal.FreeHGlobal(pathPtr);
        }
    }
}
