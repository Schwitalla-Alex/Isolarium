using Isolarium.HyperV;

namespace Isolarium.Tests.HyperV;

public class VmConnectLauncherTests
{
    [Fact]
    public void Argumente_VerwendenDieVmId()
    {
        var id = Guid.Parse("97b34c1c-75e5-4182-b765-9c8bc56ba9c1");
        Assert.Equal(["localhost", "-G", "97b34c1c-75e5-4182-b765-9c8bc56ba9c1"], VmConnectLauncher.BuildArguments(id));
    }
}
