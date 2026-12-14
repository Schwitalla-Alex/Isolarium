using System.Diagnostics;
using System.Security.Principal;
using Isolarium.Core.Localization;
using Isolarium.Setup.Core.Resources;
using Microsoft.Win32;

namespace Isolarium.Setup.Core;

/// <summary>Zustand eines Windows-Dienstes.</summary>
public enum ServiceState
{
    Missing,
    Stopped,
    Running,
}

/// <summary>Bewertung einer Zeile der Systemprüfung. Keine Zeile verhindert die Installation.</summary>
public enum CheckState
{
    Ok,
    Info,
    Warning,
}

public sealed record SystemCheckItem(CheckState State, string Title, string Text);

/// <param name="CanJoinGroup">Die Gruppe „Hyper-V-Administratoren“ gibt es, das Konto ist aber nicht Mitglied.</param>
/// <param name="NeedsRelogon">Das Konto ist Mitglied, die Anmeldung kennt das aber noch nicht.</param>
public sealed record SystemCheckResult(IReadOnlyList<SystemCheckItem> Items, bool CanJoinGroup, bool NeedsRelogon)
{
    public bool HasWarnings => Items.Any(i => i.State == CheckState.Warning);
}

/// <summary>Was die Systemprüfung über den Rechner wissen muss (in Tests eine Attrappe). Alles nur lesend.</summary>
public interface ISystemProbe
{
    /// <summary>EditionID aus der Registry, z. B. „Professional“, „Enterprise“, „Core“ (Home).</summary>
    string? EditionId { get; }
    bool IsServer { get; }

    /// <summary>Dienst „vmms“ (Hyper-V-VM-Verwaltung).</summary>
    ServiceState HyperVService { get; }

    /// <summary>WindowsSandbox.exe vorhanden (Feature „Windows-Sandbox“ aktiviert).</summary>
    bool SandboxInstalled { get; }

    /// <summary>Befehlszeile wsb.exe vorhanden (neue Sandbox-Version).</summary>
    bool WsbAvailable { get; }

    /// <summary>Die lokale Gruppe „Hyper-V-Administratoren“ gibt es (erst mit Hyper-V).</summary>
    bool HyperVGroupExists { get; }

    /// <summary>Die aktuelle Anmeldung enthält die Gruppe (wirksam).</summary>
    bool IsGroupMemberInToken { get; }

    /// <summary>Das Konto steht in der Gruppe (ggf. erst nach neuer Anmeldung wirksam).</summary>
    bool IsGroupMemberInAccount { get; }

    /// <summary>SID des angemeldeten Kontos (für den Helfer, der es in die Gruppe aufnimmt).</summary>
    string? UserSid { get; }
}

/// <summary>Bewertet die Angaben der Systemprüfung (angelehnt an scripts\Test-HyperV.ps1).</summary>
public static class SystemChecker
{
    public static SystemCheckResult Evaluate(ISystemProbe probe)
    {
        var items = new List<SystemCheckItem>();

        // Windows-Edition
        var edition = EditionName(probe.EditionId);
        if (probe.IsServer)
            items.Add(new(CheckState.Info, SetupStrings.Check_Edition_Title, Loc.Format(SetupStrings.Check_Edition_Server, ("edition", edition))));
        else if (IsHome(probe.EditionId))
            items.Add(new(CheckState.Warning, SetupStrings.Check_Edition_Title, SetupStrings.Check_Edition_Home));
        else
            items.Add(new(CheckState.Ok, SetupStrings.Check_Edition_Title, Loc.Format(SetupStrings.Check_Edition_Ok, ("edition", edition))));

        // Hyper-V
        items.Add(probe.HyperVService switch
        {
            ServiceState.Running => new(CheckState.Ok, SetupStrings.Check_HyperV_Title, SetupStrings.Check_HyperV_Ok),
            ServiceState.Stopped => new(CheckState.Warning, SetupStrings.Check_HyperV_Title, SetupStrings.Check_HyperV_Stopped),
            _ => new(CheckState.Warning, SetupStrings.Check_HyperV_Title, SetupStrings.Check_HyperV_Missing),
        });

        // Windows Sandbox und wsb.exe
        if (!probe.SandboxInstalled)
            items.Add(new(CheckState.Warning, SetupStrings.Check_Sandbox_Title, SetupStrings.Check_Sandbox_Missing));
        else if (!probe.WsbAvailable)
            items.Add(new(CheckState.Info, SetupStrings.Check_Sandbox_Title, SetupStrings.Check_Sandbox_NoWsb));
        else
            items.Add(new(CheckState.Ok, SetupStrings.Check_Sandbox_Title, SetupStrings.Check_Sandbox_Ok));

        // Gruppe „Hyper-V-Administratoren“
        var canJoin = false;
        var relogon = false;
        if (!probe.HyperVGroupExists)
            items.Add(new(CheckState.Info, SetupStrings.Check_Group_Title, SetupStrings.Check_Group_NoGroup));
        else if (probe.IsGroupMemberInToken)
            items.Add(new(CheckState.Ok, SetupStrings.Check_Group_Title, SetupStrings.Check_Group_Member));
        else if (probe.IsGroupMemberInAccount)
        {
            relogon = true;
            items.Add(new(CheckState.Info, SetupStrings.Check_Group_Title, SetupStrings.Check_Group_Relogon));
        }
        else
        {
            canJoin = true;
            items.Add(new(CheckState.Warning, SetupStrings.Check_Group_Title, SetupStrings.Check_Group_NotMember));
        }

        return new SystemCheckResult(items, canJoin, relogon);
    }

    /// <summary>Windows Home heißt intern „Core“ (auch „CoreN“, „CoreSingleLanguage“, „CoreCountrySpecific“).</summary>
    public static bool IsHome(string? editionId) =>
        editionId != null && editionId.StartsWith("Core", StringComparison.OrdinalIgnoreCase);

    /// <summary>Anzeigename der Edition (Markennamen, nicht übersetzt).</summary>
    public static string EditionName(string? editionId) => editionId switch
    {
        null or "" => "Windows",
        "Professional" or "ProfessionalN" => "Windows Pro",
        "ProfessionalEducation" or "ProfessionalEducationN" => "Windows Pro Education",
        "ProfessionalWorkstation" or "ProfessionalWorkstationN" => "Windows Pro for Workstations",
        "Enterprise" or "EnterpriseN" => "Windows Enterprise",
        "EnterpriseS" or "EnterpriseSN" => "Windows Enterprise LTSC",
        "Education" or "EducationN" => "Windows Education",
        "IoTEnterprise" or "IoTEnterpriseS" => "Windows IoT Enterprise",
        _ when IsHome(editionId) => "Windows Home",
        _ => "Windows " + editionId,
    };
}

/// <summary>Liest die Angaben für die Systemprüfung vom echten System – ohne Administratorrechte, ohne etwas zu ändern.</summary>
public sealed class WindowsSystemProbe : ISystemProbe
{
    private readonly Lazy<(bool Exists, bool Account)> _group;

    public WindowsSystemProbe()
    {
        using var nt = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
        EditionId = nt?.GetValue("EditionID") as string;
        IsServer = (nt?.GetValue("InstallationType") as string)?.StartsWith("Server", StringComparison.OrdinalIgnoreCase) == true;
        _group = new Lazy<(bool, bool)>(ReadGroup);
    }

    public string? EditionId { get; }
    public bool IsServer { get; }

    public ServiceState HyperVService
    {
        get
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\vmms");
            if (key == null)
                return ServiceState.Missing;
            // Prozessnamen sind auch ohne Administratorrechte sichtbar
            var processes = Process.GetProcessesByName("vmms");
            var running = processes.Length > 0;
            foreach (var p in processes) p.Dispose();
            return running ? ServiceState.Running : ServiceState.Stopped;
        }
    }

    public bool SandboxInstalled => File.Exists(Path.Combine(Environment.SystemDirectory, "WindowsSandbox.exe"));

    /// <summary>Wie die App (Isolarium.Sandbox.ProcessRunner.FindExecutable): App-Alias aus dem Store, System32, PATH.</summary>
    public bool WsbAvailable
    {
        get
        {
            var candidates = new List<string>
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "WindowsApps", "wsb.exe"),
                Path.Combine(Environment.SystemDirectory, "wsb.exe"),
            };
            var path = Environment.GetEnvironmentVariable("PATH") ?? "";
            candidates.AddRange(path.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(dir => Path.IsPathFullyQualified(dir))
                .Select(dir => Path.Combine(dir, "wsb.exe")));
            return candidates.Any(File.Exists);
        }
    }

    public bool HyperVGroupExists => _group.Value.Exists;

    public bool IsGroupMemberInToken
    {
        get
        {
            using var identity = WindowsIdentity.GetCurrent();
            return new WindowsPrincipal(identity).IsInRole(new SecurityIdentifier(HyperVAdminGroup.GroupSid));
        }
    }

    public bool IsGroupMemberInAccount => _group.Value.Account;

    public string? UserSid { get; } = HyperVAdminGroup.CurrentUserSid();

    private static (bool Exists, bool Account) ReadGroup()
    {
        if (HyperVAdminGroup.TryGetGroupName() is not { } name)
            return (false, false);
        var sid = HyperVAdminGroup.CurrentUserSid();
        return (true, sid != null && HyperVAdminGroup.IsDirectMember(name, sid));
    }
}
