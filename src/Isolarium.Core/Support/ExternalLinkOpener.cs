using System.Diagnostics;

namespace Isolarium.Core.Support;

/// <summary>Öffnet Webadressen im Standardbrowser – nur Adressen, die <see cref="ExternalUrl"/> zulässt.</summary>
public interface IExternalLinkOpener
{
    /// <summary>True, wenn der Browser gestartet werden konnte.</summary>
    bool OpenUrl(string url);
}

/// <summary>Windows: Übergabe an die Shell (Standardbrowser).</summary>
public sealed class ExternalLinkOpener : IExternalLinkOpener
{
    public bool OpenUrl(string url)
    {
        if (!ExternalUrl.TryParse(url, out var uri))
            return false;
        try
        {
            using var process = Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
            return true;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            return false;
        }
    }
}
