using InsurerPortal.Domain.Users;

namespace InsurerPortal.Tests.Unit.Users;

public class PortalAccessTests
{
    [Theory]
    [InlineData("INSBO")]
    [InlineData("INSRO")]
    [InlineData("INSDO")]
    [InlineData("INSHO")]
    [InlineData(" insho ")]
    public void Insurer_and_mp_power_accept_the_office_groups(string group)
    {
        Assert.True(PortalAccess.IsGroupAllowed(PortalType.Insurer, group));
        Assert.True(PortalAccess.IsGroupAllowed(PortalType.MpPower, group));
    }

    [Fact]
    public void Insurer_rejects_the_agent_group_and_agent_accepts_only_it()
    {
        Assert.False(PortalAccess.IsGroupAllowed(PortalType.Insurer, "INSAG"));
        Assert.True(PortalAccess.IsGroupAllowed(PortalType.Agent, "INSAG"));
        Assert.False(PortalAccess.IsGroupAllowed(PortalType.Agent, "INSHO"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("OTHER")]
    public void Empty_or_unknown_groups_are_rejected(string? group)
    {
        Assert.False(PortalAccess.IsGroupAllowed(PortalType.Insurer, group));
        Assert.False(PortalAccess.IsGroupAllowed(PortalType.Agent, group));
    }
}
