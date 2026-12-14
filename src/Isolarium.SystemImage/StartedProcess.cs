namespace Isolarium.SystemImage;

/// <summary>Ein gestarteter Prozess (in Tests durch eine Attrappe ersetzt).</summary>
public interface IStartedProcess : IDisposable
{
    bool HasExited { get; }
    int ExitCode { get; }
    void Kill();
    bool WaitForExit(TimeSpan timeout);
}
