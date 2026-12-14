using System.IO;
using System.IO.Compression;
using Isolarium.Setup.Core;

namespace Isolarium.Tests.Setup;

/// <summary>
/// Eigener Testordner in %TEMP% mit Programm- und Datenordner. Kein Zugriff auf Startmenü, Desktop, Registry oder
/// den echten Datenordner – alles läuft über Attrappen.
/// </summary>
internal sealed class SetupSandbox : IDisposable
{
    public SetupSandbox()
    {
        Root = Path.Combine(Path.GetTempPath(), "Isolarium.Tests", "Setup-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Root);
        Paths = new FakePaths(Path.Combine(Root, "Programs", "Isolarium"), Path.Combine(Root, "Data", "Isolarium"));
    }

    public string Root { get; }
    public FakePaths Paths { get; }
    public FakePayload Payload { get; } = new();
    public FakeShortcuts Shortcuts { get; } = new();
    public FakeProcesses Processes { get; } = new();
    public FakeUninstallEntry Entry { get; } = new();
    public FakeDeferredDeleter Deleter { get; } = new();

    public InstallService CreateService() => new(Paths, Payload, Shortcuts, Processes, Entry, Deleter);

    public void Dispose()
    {
        try { Directory.Delete(Root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}

internal sealed class FakePaths(string defaultInstallDirectory, string userDataDirectory) : IPathProvider
{
    public string DefaultInstallDirectory { get; } = defaultInstallDirectory;
    public string UserDataDirectory { get; } = userDataDirectory;
    public string AppExecutableName => WindowsPathProvider.AppExe;
    public string UninstallerExecutableName => WindowsPathProvider.UninstallerExe;
}

/// <summary>Installationspaket im Speicher; Dateien und Inhalte frei wählbar.</summary>
internal sealed class FakePayload : IPayloadProvider
{
    public Dictionary<string, string> Files { get; set; } = new()
    {
        ["Isolarium.exe"] = "app",
        ["Isolarium.dll"] = "lib",
        ["Isolarium.Setup.exe"] = "uninstaller",
        ["en/Isolarium.resources.dll"] = "en",
    };

    public bool IsAvailable { get; set; } = true;
    public string Version { get; set; } = "9.8.7";

    public Stream OpenPayload()
    {
        var memory = new MemoryStream();
        using (var zip = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, content) in Files)
            {
                using var writer = new StreamWriter(zip.CreateEntry(name).Open());
                writer.Write(content);
            }
        }
        memory.Position = 0;
        return memory;
    }
}

internal sealed class FakeShortcuts : IShortcutService
{
    public List<string> Existing { get; } = [];
    public bool Fail { get; set; }

    public IReadOnlyList<string> CreateShortcuts(ShortcutRequest request)
    {
        if (Fail)
            throw new IOException("Testfehler");
        var created = new List<string>();
        if (request.CreateMenuShortcut) created.Add(@"X:\Startmenue\Isolarium.lnk");
        if (request.CreateDesktopShortcut) created.Add(@"X:\Desktop\Isolarium.lnk");
        Existing.AddRange(created);
        return created;
    }

    public void RemoveShortcuts(IEnumerable<string> shortcutPaths)
    {
        foreach (var p in shortcutPaths) Existing.Remove(p);
    }
}

internal sealed class FakeProcesses : IProcessService
{
    public bool Running { get; set; }
    public string? CurrentExecutablePath { get; set; }
    public List<string> Started { get; } = [];

    public bool IsRunningFrom(string installDirectory, IEnumerable<string> executableNames) => Running;
    public void Start(string executablePath, string workingDirectory) => Started.Add(executablePath);
}

internal sealed class FakeUninstallEntry : IUninstallEntry
{
    public string? Location { get; set; }
    public string? Version { get; private set; }
    public string? UninstallerPath { get; private set; }

    public string? ReadInstallLocation() => Location;

    public void Write(InstallManifest manifest, long sizeBytes, string uninstallerPath, string iconPath)
    {
        Location = manifest.InstallDirectory;
        Version = manifest.Version;
        UninstallerPath = uninstallerPath;
    }

    public void Remove()
    {
        Location = null;
        Version = null;
    }
}

internal sealed class FakeDeferredDeleter : IDeferredDeleter
{
    public List<string> Scheduled { get; } = [];
    public void ScheduleAfterExit(IReadOnlyList<string> files, string directory) => Scheduled.AddRange(files);
}

internal sealed class FakeProbe : ISystemProbe
{
    public string? EditionId { get; set; } = "Professional";
    public bool IsServer { get; set; }
    public ServiceState HyperVService { get; set; } = ServiceState.Running;
    public bool SandboxInstalled { get; set; } = true;
    public bool WsbAvailable { get; set; } = true;
    public bool HyperVGroupExists { get; set; } = true;
    public bool IsGroupMemberInToken { get; set; } = true;
    public bool IsGroupMemberInAccount { get; set; } = true;
    public string? UserSid { get; set; } = "S-1-5-21-1111111111-2222222222-3333333333-1001";
}

internal sealed class FakeElevation : IElevationService
{
    public List<string> Calls { get; } = [];
    public GroupJoinOutcome Result { get; set; } = GroupJoinOutcome.Joined;

    public GroupJoinOutcome JoinHyperVAdministrators(string userSid)
    {
        Calls.Add(userSid);
        return Result;
    }
}

internal sealed class FakeFolderPicker : IFolderPicker
{
    public string? Result { get; set; }
    public string? PickFolder(string? initialDirectory) => Result;
}

internal sealed class FakeLicense : ILicenseViewer
{
    public int Shown { get; private set; }
    public void Show() => Shown++;
}
