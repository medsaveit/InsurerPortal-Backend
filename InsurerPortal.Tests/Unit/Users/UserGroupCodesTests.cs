using InsurerPortal.Domain.Users;

namespace InsurerPortal.Tests.Unit.Users;

public class UserGroupCodesTests
{
    [Theory]
    [InlineData("INSBO", UserGroup.BranchOffice)]
    [InlineData("insro", UserGroup.RegionalOffice)]
    [InlineData(" INSDO ", UserGroup.DivisionalOffice)]
    [InlineData("INSHO", UserGroup.HeadOffice)]
    [InlineData("SOMETHING", UserGroup.Unknown)]
    [InlineData(null, UserGroup.Unknown)]
    public void FromCode_maps_legacy_codes(string? code, UserGroup expected)
    {
        Assert.Equal(expected, UserGroupCodes.FromCode(code));
    }

    [Theory]
    [InlineData(UserGroup.BranchOffice, "INSBO")]
    [InlineData(UserGroup.HeadOffice, "INSHO")]
    [InlineData(UserGroup.Unknown, "")]
    public void ToCode_returns_legacy_code(UserGroup group, string expected)
    {
        Assert.Equal(expected, group.ToCode());
    }
}
