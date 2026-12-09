using Isolarium.Sandbox;

namespace Isolarium.Tests.Sandbox;

/// <summary>Attrappe für Programmaufrufe: liefert vorgegebene Antworten und merkt sich die Aufrufe.</summary>
internal sealed class FakeProcessRunner : IProcessRunner
{
    public HashSet<string> Executables { get; } = new(StringComparer.OrdinalIgnoreCase) { "wsb.exe" };
    public HashSet<string> RunningProcesses { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<IReadOnlyList<string>> Calls { get; } = [];
    public List<string> OpenedFiles { get; } = [];
    public Dictionary<string, string> TempFiles { get; } = [];

    /// <summary>Antwort je erstem Argument („list“, „start“ …).</summary>
    public Dictionary<string, ProcessResult> Responses { get; } = new(StringComparer.OrdinalIgnoreCase)
    {
        ["list"] = new(0, """{ "WindowsSandboxEnvironments": [] }""", ""),
        ["start"] = new(0, """{ "Id": "e415c805-45d1-48e0-b23f-ed7e02eeecfe" }""", ""),
        ["connect"] = new(0, "", ""),
        ["stop"] = new(0, "", ""),
    };

    public Task<ProcessResult> RunAsync(string fileName, IReadOnlyList<string> arguments, CancellationToken cancellationToken = default)
    {
        Calls.Add(arguments);
        return Task.FromResult(Responses[arguments[0]]);
    }

    public void OpenWithShell(string path) => OpenedFiles.Add(path);

    public bool IsAnyProcessRunning(params string[] processNames) => processNames.Any(RunningProcesses.Contains);

    public string? FindExecutable(string fileName) => Executables.Contains(fileName) ? @"C:\Fake\" + fileName : null;

    public string WriteTempFile(string fileName, string content)
    {
        var path = @"C:\Temp\" + fileName;
        TempFiles[path] = content;
        return path;
    }

    public void SetRunning(string id) =>
        Responses["list"] = new(0, $$"""{ "WindowsSandboxEnvironments": [ { "Id": "{{id}}" } ] }""", "");
}
