using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Models.ClaimMis;
using InsurerPortal.Application.Models.Claims;
using InsurerPortal.Application.Services.ClaimMis;
using InsurerPortal.Tests.Support.Account;
using InsurerPortal.Tests.Support.ClaimMis;
using InsurerPortal.Tests.Support.Claims;

namespace InsurerPortal.Tests.Unit.ClaimMis;

public class SearchClaimMisServiceTests
{
    private static ClaimMisSearchQuery ValidQuery(
        string reportType = ClaimMisReportType.Detail,
        string claimType = ClaimMisClaimType.Received,
        string regionalOfficeCode = "21",
        string branchOfficeCode = "210000",
        string policyNo = "") =>
        new(reportType, claimType, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), regionalOfficeCode, branchOfficeCode, policyNo);

    [Fact]
    public async Task Missing_company_is_rejected()
    {
        var preAuthRepository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSHO", "", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new SearchClaimMisService(new FakeClaimMisRepository(), preAuthRepository, new FakeCurrentUser());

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
        var preAuthRepository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile(loginType, "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new SearchClaimMisService(new FakeClaimMisRepository(), preAuthRepository, new FakeCurrentUser());
        var query = ValidQuery(regionalOfficeCode: "", branchOfficeCode: "");

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.ExecuteAsync(query));

        Assert.True(ex.Errors.ContainsKey(nameof(ClaimMisSearchQuery.RegionalOfficeCode)));
    }

    [Fact]
    public async Task Branch_office_is_additionally_required_for_branch_office_logins()
    {
        var preAuthRepository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSBO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new SearchClaimMisService(new FakeClaimMisRepository(), preAuthRepository, new FakeCurrentUser());
        var query = ValidQuery(branchOfficeCode: "");

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.ExecuteAsync(query));

        Assert.True(ex.Errors.ContainsKey(nameof(ClaimMisSearchQuery.BranchOfficeCode)));
    }

    [Fact]
    public async Task Policy_no_is_required_for_policy_dump_report()
    {
        var preAuthRepository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSHO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var service = new SearchClaimMisService(new FakeClaimMisRepository(), preAuthRepository, new FakeCurrentUser());
        var query = ValidQuery(reportType: ClaimMisReportType.PolicyDump, policyNo: "");

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.ExecuteAsync(query));

        Assert.True(ex.Errors.ContainsKey(nameof(ClaimMisSearchQuery.PolicyNo)));
    }

    [Theory]
    [InlineData(ClaimMisReportType.Detail, ClaimMisClaimType.Received, "DetailReceived")]
    [InlineData(ClaimMisReportType.Detail, ClaimMisClaimType.Approved, "DetailApproved")]
    [InlineData(ClaimMisReportType.Detail, ClaimMisClaimType.Pending, "DetailPending")]
    [InlineData(ClaimMisReportType.Detail, ClaimMisClaimType.ReimbursementIntimation, "DetailReimbursement")]
    [InlineData(ClaimMisReportType.Detail, ClaimMisClaimType.Rejection, "DetailRejection")]
    [InlineData(ClaimMisReportType.Summary, ClaimMisClaimType.Received, "Summary")]
    [InlineData(ClaimMisReportType.Summary, ClaimMisClaimType.ReimbursementIntimation, "Summary")]
    [InlineData(ClaimMisReportType.Summary, ClaimMisClaimType.Rejection, "Summary")]
    [InlineData(ClaimMisReportType.Summary, ClaimMisClaimType.Approved, "SummaryApproved")]
    [InlineData(ClaimMisReportType.Summary, ClaimMisClaimType.Pending, "SummaryPending")]
    public async Task Request_is_routed_to_the_matching_repository_method(string reportType, string claimType, string expectedMethod)
    {
        var preAuthRepository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSHO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var claimMisRepository = new FakeClaimMisRepository();
        var service = new SearchClaimMisService(claimMisRepository, preAuthRepository, new FakeCurrentUser());

        await service.ExecuteAsync(ValidQuery(reportType, claimType));

        Assert.Equal(expectedMethod, claimMisRepository.LastMethodCalled);
    }

    [Fact]
    public async Task Policy_dump_report_routes_to_policy_dump_regardless_of_claim_type()
    {
        var preAuthRepository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSHO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var claimMisRepository = new FakeClaimMisRepository();
        var service = new SearchClaimMisService(claimMisRepository, preAuthRepository, new FakeCurrentUser());

        await service.ExecuteAsync(ValidQuery(ClaimMisReportType.PolicyDump, ClaimMisClaimType.Pending, policyNo: "POL123"));

        Assert.Equal("PolicyDump", claimMisRepository.LastMethodCalled);
    }

    [Fact]
    public async Task Head_office_login_with_a_specific_branch_uses_that_branchs_own_brid()
    {
        var preAuthRepository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSHO", "C001", "999999", "21", "2100", "", "HOBRID", "", "1"),
            BranchOffices = [new BranchOfficeOption("Branch One", "210000", "B001")],
        };
        var claimMisRepository = new FakeClaimMisRepository();
        var service = new SearchClaimMisService(claimMisRepository, preAuthRepository, new FakeCurrentUser());

        await service.ExecuteAsync(ValidQuery(branchOfficeCode: "210000"));

        Assert.Equal("B001", claimMisRepository.LastProfile!.Brid);
    }

    [Fact]
    public async Task Head_office_login_with_all_branches_keeps_its_own_profile_brid()
    {
        var preAuthRepository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSHO", "C001", "999999", "21", "2100", "", "HOBRID", "", "1"),
        };
        var claimMisRepository = new FakeClaimMisRepository();
        var service = new SearchClaimMisService(claimMisRepository, preAuthRepository, new FakeCurrentUser());

        await service.ExecuteAsync(ValidQuery(branchOfficeCode: "All"));

        Assert.Equal("HOBRID", claimMisRepository.LastProfile!.Brid);
    }

    [Fact]
    public async Task Non_head_office_login_always_keeps_its_own_profile_brid()
    {
        var preAuthRepository = new FakePreAuthRepository
        {
            Profile = new PreAuthProfile("INSRO", "C001", "210000", "21", "2100", "210000", "B001", "", "1"),
        };
        var claimMisRepository = new FakeClaimMisRepository();
        var service = new SearchClaimMisService(claimMisRepository, preAuthRepository, new FakeCurrentUser());

        await service.ExecuteAsync(ValidQuery());

        Assert.Equal("B001", claimMisRepository.LastProfile!.Brid);
    }
}
