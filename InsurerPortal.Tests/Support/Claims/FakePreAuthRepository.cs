using InsurerPortal.Application.Interfaces.Claims;
using InsurerPortal.Application.Models.Claims;

namespace InsurerPortal.Tests.Support.Claims;

public sealed class FakePreAuthRepository : IPreAuthRepository
{
    public PreAuthProfile Profile { get; set; } = new(
        LoginType: "INSHO",
        CompanyCode: "C001",
        Bodo: "210000",
        RegionalOfficeCode: "21",
        DivisionalOfficeCode: "2100",
        BranchOfficeCode: "210000",
        Brid: "B001",
        PlanId: "",
        Sector: "1");

    public IReadOnlyList<CompanyOption> Companies { get; set; } = [new CompanyOption("Oriental Insurance", "C001")];

    public IReadOnlyList<RegionalOfficeOption> RegionalOffices { get; set; } =
        [new RegionalOfficeOption("21 : Region One", "21"), new RegionalOfficeOption("22 : Region Two", "22")];

    public IReadOnlyList<BranchOfficeOption> BranchOffices { get; set; } =
        [new BranchOfficeOption("Branch One", "210000", "B001")];

    public IReadOnlyList<PreAuthRecord> SearchResults { get; set; } = [];

    public IReadOnlyList<ClaimAuditRecord> ClaimAuditResults { get; set; } = [];

    public string? LastRegionalOfficeCodeRequested { get; private set; }

    public PreAuthSearchQuery? LastSearchQuery { get; private set; }

    public string? CapturedClaimAuditLoginId { get; private set; }

    public string? CapturedClaimAuditLoginType { get; private set; }

    public string? CapturedClaimAuditSearchValue { get; private set; }

    public ClaimAuditSearchType? CapturedClaimAuditSearchType { get; private set; }

    public Task<PreAuthBootstrap> GetBootstrapAsync(string loginId, CancellationToken cancellationToken = default) =>
        Task.FromResult(new PreAuthBootstrap(Profile, Companies));

    public Task<IReadOnlyList<RegionalOfficeOption>> GetRegionalOfficesAsync(
        string loginId, PreAuthProfile profile, CancellationToken cancellationToken = default) =>
        Task.FromResult(RegionalOffices);

    public Task<IReadOnlyList<BranchOfficeOption>> GetBranchOfficesAsync(
        string loginId, PreAuthProfile profile, string regionalOfficeCode, CancellationToken cancellationToken = default)
    {
        LastRegionalOfficeCodeRequested = regionalOfficeCode;
        return Task.FromResult(BranchOffices);
    }

    public Task<IReadOnlyList<PreAuthRecord>> SearchAsync(
        string loginId, PreAuthProfile profile, PreAuthSearchQuery query, CancellationToken cancellationToken = default)
    {
        LastSearchQuery = query;
        return Task.FromResult(SearchResults);
    }

    public Task<IReadOnlyList<ClaimAuditRecord>> SearchClaimAuditAsync(
        string loginId, string loginType, string searchValue, ClaimAuditSearchType searchType,
        CancellationToken cancellationToken = default)
    {
        CapturedClaimAuditLoginId = loginId;
        CapturedClaimAuditLoginType = loginType;
        CapturedClaimAuditSearchValue = searchValue;
        CapturedClaimAuditSearchType = searchType;
        return Task.FromResult(ClaimAuditResults);
    }
}
