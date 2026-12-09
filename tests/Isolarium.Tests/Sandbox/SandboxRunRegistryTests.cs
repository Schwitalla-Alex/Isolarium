using System.IO;
using Isolarium.Sandbox;

namespace Isolarium.Tests.Sandbox;

public sealed class SandboxRunRegistryTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "Isolarium-Test-" + Guid.NewGuid().ToString("N"));
    private static readonly DateTime Now = new(2026, 12, 9, 11, 0, 0);

    private SandboxRunRegistry Create() => new(Path.Combine(_folder, "laufend.json"));

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void LaeuftMitGemerkterId_ProfilBekannt()
    {
        var registry = Create();
        registry.Remember("TEST-Profil", "abc", Now);
        Assert.Equal("TEST-Profil", Create().RunningProfile(new SandboxStatus(true, "ABC", true)));
    }

    [Fact]
    public void AndereSandboxLaeuft_EintragVerworfen()
    {
        var registry = Create();
        registry.Remember("TEST-Profil", "abc", Now);
        Assert.Null(registry.RunningProfile(new SandboxStatus(true, "xyz", true)));
        Assert.Null(registry.Get());
    }

    [Fact]
    public void KeineLaeuft_EintragVerworfen()
    {
        var registry = Create();
        registry.Remember("TEST-Profil", "abc", Now);
        Assert.Null(registry.RunningProfile(SandboxStatus.NotRunning, Now.AddMinutes(5)));
        Assert.False(File.Exists(registry.File));
    }

    [Fact]
    public void KurzNachDemStart_VeralteterStatus_EintragBleibt()
    {
        var registry = Create();
        registry.Remember("TEST-Profil", "abc", Now);
        Assert.Null(registry.RunningProfile(SandboxStatus.NotRunning, Now.AddSeconds(5)));
        Assert.Equal("TEST-Profil", registry.RunningProfile(new SandboxStatus(true, "abc", true), Now.AddSeconds(6)));
    }

    [Fact]
    public void OhneWsb_IdNull_PasstZuNull()
    {
        var registry = Create();
        registry.Remember("TEST-Profil", null, Now);
        Assert.Equal("TEST-Profil", registry.RunningProfile(new SandboxStatus(true, null, true)));
    }

    [Fact]
    public void Umbenennen_ZiehtNamenMit()
    {
        var registry = Create();
        registry.Remember("TEST-Alt", "abc", Now);
        registry.Rename("test-alt", "TEST-Neu");
        Assert.Equal("TEST-Neu", registry.Get()!.Profile);

        registry.Rename("Anderes", "X");
        Assert.Equal("TEST-Neu", registry.Get()!.Profile);
    }

    [Fact]
    public void BeschaedigteDatei_Null()
    {
        Directory.CreateDirectory(_folder);
        var registry = Create();
        File.WriteAllText(registry.File, "kaputt");
        Assert.Null(registry.Get());
    }
}
