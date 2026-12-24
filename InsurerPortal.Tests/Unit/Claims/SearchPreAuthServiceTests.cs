using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Models.Claims;
using InsurerPortal.Application.Services.Claims;
using InsurerPortal.Tests.Support.Account;
using InsurerPortal.Tests.Support.Claims;

namespace InsurerPortal.Tests.Unit.Claims;

public class SearchPreAuthServiceTests
{
    private static PreAuthSearchQuery ValidQuery() =>
        new(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "21", "210000");

    [Fact]
    public async Task Missing_company_is_rejected()
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSHO", "", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new SearchPreAuthService(repository, new FakeCurrentUser());

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.ExecuteAsync(ValidQuery()));

        Assert.True(ex.Errors.ContainsKey(nameof(PreAuthProfile.CompanyCode)));
    }

    [Theory]
    [InlineData("INSRO")]
    [InlineData("INSDO")]
    [InlineData("INSBO")]
    [InlineData("INSHO")]
    public async Task Regional_office_is_required_for_scoped_logins(string loginType)
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile(loginType, "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new SearchPreAuthService(repository, new FakeCurrentUser());
        var query = new PreAuthSearchQuery(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "", "");

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.ExecuteAsync(query));

        Assert.True(ex.Errors.ContainsKey(nameof(PreAuthSearchQuery.RegionalOfficeCode)));
    }

    [Fact]
    public async Task Branch_office_is_additionally_required_for_branch_office_logins()
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSBO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new SearchPreAuthService(repository, new FakeCurrentUser());
        var query = new PreAuthSearchQuery(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "21", "");

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.ExecuteAsync(query));

        Assert.True(ex.Errors.ContainsKey(nameof(PreAuthSearchQuery.BranchOfficeCode)));
    }

    [Fact]
    public async Task Provincial_login_does_not_require_a_regional_office()
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSPR", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new SearchPreAuthService(repository, new FakeCurrentUser());
        var query = new PreAuthSearchQuery(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "", "");

        await service.ExecuteAsync(query);
    }

    [Fact]
    public async Task Valid_request_is_forwarded_to_the_repository()
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSHO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new SearchPreAuthService(repository, new FakeCurrentUser());

        await service.ExecuteAsync(ValidQuery());

        Assert.Equal(ValidQuery(), repository.LastSearchQuery);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ClaimAudit_rejects_an_empty_search_value(string? searchValue)
    {
        var service = new SearchPreAuthService(new FakePreAuthRepository(), new FakeCurrentUser());

        var ex = await Assert.ThrowsAsync<ValidationException>(
            () => service.ExecuteClaimAuditAsync(searchValue!, ClaimAuditSearchType.FileNo));

        Assert.True(ex.Errors.ContainsKey("searchValue"));
    }

    [Fact]
    public async Task ClaimAudit_trims_the_search_value_and_uses_the_bootstrap_loginType()
    {
        var repository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSRO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new SearchPreAuthService(repository, new FakeCurrentUser { LoginId = "DLIHUB" });

        await service.ExecuteClaimAuditAsync("  POL123  ", ClaimAuditSearchType.PolicyNo);

        Assert.Equal("DLIHUB", repository.CapturedClaimAuditLoginId);
        Assert.Equal("INSRO", repository.CapturedClaimAuditLoginType);
        Assert.Equal("POL123", repository.CapturedClaimAuditSearchValue);
        Assert.Equal(ClaimAuditSearchType.PolicyNo, repository.CapturedClaimAuditSearchType);
    }

    [Fact]
    public async Task ClaimAudit_returns_the_repository_records_unchanged()
    {
        var expected = new List<ClaimAuditRecord>
        {
            new("F1", "IC1", "P1", "C1", "Member One", "01/01/2026", "Hospital One",
                "1000.00", "900.00", "100.00", "Approved", "FL1", "M1", "CC1", "NP1"),
        };
        var repository = new FakePreAuthRepository { ClaimAuditResults = expected };
        var service = new SearchPreAuthService(repository, new FakeCurrentUser());

        var result = await service.ExecuteClaimAuditAsync("IC1", ClaimAuditSearchType.IcClaimNo);

        Assert.Same(expected, result);
    }
}
