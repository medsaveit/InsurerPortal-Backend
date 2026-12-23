using InsurerPortal.Application.Models.Claims;
using InsurerPortal.Application.Services.Claims;
using InsurerPortal.Tests.Support.Account;
using InsurerPortal.Tests.Support.Claims;

namespace InsurerPortal.Tests.Unit.Claims;

public class GetClaimsOfficeFiltersServiceTests
{
    [Fact]
    public async Task Head_office_login_gets_a_select_placeholder_before_its_regional_offices()
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSHO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new GetClaimsOfficeFiltersService(repository, new FakeCurrentUser());

        var result = await service.ExecuteAsync();

        Assert.Equal("Select", result.RegionalOffices[0].Name);
        Assert.Equal("All", result.RegionalOffices[0].Code);
        Assert.Equal(repository.RegionalOffices.Count + 1, result.RegionalOffices.Count);
    }

    [Fact]
    public async Task Head_office_login_does_not_get_initial_branch_offices_until_a_regional_office_is_chosen()
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSHO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new GetClaimsOfficeFiltersService(repository, new FakeCurrentUser());

        var result = await service.ExecuteAsync();

        Assert.Empty(result.BranchOffices);
    }

    [Theory]
    [InlineData("INSRO")]
    [InlineData("INSDO")]
    [InlineData("INSBO")]
    public async Task Scoped_logins_get_their_branch_offices_immediately(string loginType)
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile(loginType, "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
            BranchOffices = [new BranchOfficeOption("Branch One", "210000", "B001"), new BranchOfficeOption("Branch Two", "210001", "B001")],
        };
        var service = new GetClaimsOfficeFiltersService(repository, new FakeCurrentUser());

        var result = await service.ExecuteAsync();

        Assert.Equal("All", result.BranchOffices[0].Code);
        Assert.Equal(3, result.BranchOffices.Count);
    }

    [Fact]
    public async Task A_single_branch_office_does_not_get_the_synthetic_all_option()
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSRO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
            BranchOffices = [new BranchOfficeOption("Branch One", "210000", "B001")],
        };
        var service = new GetClaimsOfficeFiltersService(repository, new FakeCurrentUser());

        var result = await service.ExecuteAsync();

        Assert.Single(result.BranchOffices);
        Assert.Equal("210000", result.BranchOffices[0].Code);
    }

    [Fact]
    public async Task Provincial_login_gets_regional_offices_but_no_branch_offices()
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSPR", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new GetClaimsOfficeFiltersService(repository, new FakeCurrentUser());

        var result = await service.ExecuteAsync();

        Assert.NotEmpty(result.RegionalOffices);
        Assert.Empty(result.BranchOffices);
    }
}
