using InsurerPortal.Application.Models.Claims;

namespace InsurerPortal.Application.Interfaces.Claims;

/// <summary>
/// Provides data access for Pre-Auth Status searches via usp_InsurerClaimStatus stored procedure.
/// Supports dynamic filter-population (companies, regional/branch offices) and record search with legacy login-type logic.
/// </summary>
public interface IPreAuthRepository
{
    /// <summary>
    /// Fetches the authenticated user's profile (login type, company, office codes, sector, plan) and company list.
    /// Single call to SP Flag='1' returns both results, avoiding redundant executions.
    /// </summary>
    Task<PreAuthBootstrap> GetBootstrapAsync(string loginId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches regional office options for the authenticated user's login type and company.
    /// Results vary by LoginType and may include special handling for specific login IDs (legacy behavior preserved in SP).
    /// </summary>
    Task<IReadOnlyList<RegionalOfficeOption>> GetRegionalOfficesAsync(
        string loginId,
        PreAuthProfile profile,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches branch office options for a specific regional office, filtered by login type and company.
    /// Single BODOCNAME string per row (SP Flag='3') is parsed here into structured fields.
    /// </summary>
    Task<IReadOnlyList<BranchOfficeOption>> GetBranchOfficesAsync(
        string loginId,
        PreAuthProfile profile,
        string regionalOfficeCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes the main Pre-Auth Status search (SP Flag='8').
    /// Filters by date range, regional/branch office, and company via the authenticated user's profile.
    /// </summary>
    Task<IReadOnlyList<PreAuthRecord>> SearchAsync(
        string loginId,
        PreAuthProfile profile,
        PreAuthSearchQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes the Claims Audit search (legacy InsurerPages/ViewClaimDoc.aspx) via
    /// Usp_getInsurerClaimDetail. Office/company scoping by login type is applied entirely inside
    /// the stored procedure; this call only passes the search inputs through.
    /// </summary>
    Task<IReadOnlyList<ClaimAuditRecord>> SearchClaimAuditAsync(
        string loginId,
        string loginType,
        string searchValue,
        ClaimAuditSearchType searchType,
        CancellationToken cancellationToken = default);
}
