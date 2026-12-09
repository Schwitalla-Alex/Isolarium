using Isolarium.Core.Models;

namespace Isolarium.Tests.Core;

public class PrivilegeStatusTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void HyperVBedienbar_WennAdministratorOderGruppenmitglied(bool elevated, bool hyperVAdmin, bool expected) =>
        Assert.Equal(expected, new PrivilegeStatus(elevated, hyperVAdmin).CanManageHyperV);
}
