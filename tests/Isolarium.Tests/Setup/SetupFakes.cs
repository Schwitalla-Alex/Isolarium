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
        Paths = new FakePaths(Path.Combine(Root, "Programs", "Isolarium"), Path.Combine(Root, "Data", "Isolarium"), AllUsersDirectory);
        AllUsersPaths = new FakePaths(AllUsersDirectory, Path.Combine(Root, "Data", "Isolarium"), AllUsersDirectory, InstallScope.AllUsers);
    }

    public string Root { get; }
    public FakePaths Paths { get; }
    public FakePaths AllUsersPaths { get; }
    public string AllUsersDirectory => Path.Combine(Root, "ProgramFiles", "Isolarium");
    public FakeShortcuts AllUsersShortcuts { get; } = new();
    public FakeUninstallEntry AllUsersEntry { get; } = new();
    public FakeDeferredDeleter AllUsersDeleter { get; } = new();
    public FakePayload Payload { get; } = new();
    public FakeShortcuts Shortcuts { get; } = new();
    public FakeProcesses Processes { get; } = new();
    public FakeUninstallEntry Entry { get; } = new();
    public FakeDeferredDeleter Deleter { get; } = new();

    public InstallService CreateService() => new(Paths, Payload, Shortcuts, Processes, Entry, Deleter);

    /// <summary>Dienst für alle Benutzer (wie im erhöhten Helfer), aber im Testordner.</summary>
    public InstallService CreateAllUsersService() => new(AllUsersPaths, Payload, AllUsersShortcuts, Processes, AllUsersEntry, AllUsersDeleter);

    public void Dispose()
    {
        try { Directory.Delete(Root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}

internal sealed class FakePaths(string defaultInstallDirectory, string userDataDirectory, string allUsersDirectory,
    InstallScope scope = InstallScope.CurrentUser) : IPathProvider
{
    public InstallScope Scope { get; } = scope;
    public string DefaultInstallDirectory { get; } = defaultInstallDirectory;
    public string AllUsersInstallDirectory { get; } = allUsersDirectory;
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
        var name = (request.Name ?? "Isolarium") + ".lnk";
        if (request.CreateMenuShortcut) created.Add(@"X:\Startmenue\" + name);
        if (request.CreateDesktopShortcut) created.Add(@"X:\Desktop\" + name);
        Existing.AddRange(created.Where(c => !Existing.Contains(c)));   // gleicher Pfad wird überschrieben
        return created;
    }

    public void RemoveShortcuts(IEnumerable<string> shortcutPaths)
    {
        foreach (var p in shortcutPaths) Existing.Remove(p);
    }
}

internal sealed class FakeProcesses : IProcessService
{
    public RunningState State { get; set; } = RunningState.NotRunning;
    public bool Running { get => State == RunningState.CurrentUser; set => State = value ? RunningState.CurrentUser : RunningState.NotRunning; }
    public string? CurrentExecutablePath { get; set; }
    public List<string> Started { get; } = [];

    public RunningState FindRunning(string installDirectory, IEnumerable<string> executableNames) => State;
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

/// <summary>
/// „Für alle Benutzer“ ohne UAC: führt den Auftrag wie der erhöhte Helfer im selben Prozess aus (Testordner) und merkt
/// sich die Aufrufe. Mit <see cref="Code"/> lässt sich ein Rückgabecode des Helfers vorgeben (z. B. abgelehnte UAC).
/// </summary>
internal sealed class FakeAllUsers(InstallService service) : IAllUsersSetup
{
    public List<AllUsersRequest> Calls { get; } = [];
    public int? Code { get; set; }

    public string InstallDirectory => service.DefaultInstallDirectory;
    public ExistingInstallation? FindExisting() => service.FindExistingInstallation();

    public int Install(bool menuShortcut, bool desktopShortcut) => Run(new AllUsersRequest(true, menuShortcut, desktopShortcut));
    public int Uninstall() => Run(new AllUsersRequest(false));

    private int Run(AllUsersRequest request)
    {
        Calls.Add(request);
        return Code ?? AllUsersHelper.Execute(service, request);
    }
}