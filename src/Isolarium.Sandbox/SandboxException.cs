using Isolarium.Core;

namespace Isolarium.Sandbox;

/// <summary>
/// Fehler bei der Windows Sandbox. Leitet von <see cref="HyperVException"/> ab, damit die
/// Oberfläche Meldung und Details genauso anzeigt wie bei Hyper-V-Fehlern.
/// </summary>
public sealed class SandboxException : HyperVException
{
    public SandboxException(string message) : base(message) { }

    public SandboxException(string message, Exception? innerException) : base(message, innerException) { }
}
