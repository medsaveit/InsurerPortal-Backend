using System.Collections.Frozen;
using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Claims;
using InsurerPortal.Application.Models.Claims;
using InsurerPortal.Domain.Users;

namespace InsurerPortal.Application.Services.Claims;

/// <summary>
/// Fetches initial filter options (companies, regional offices, branch offices) for Claims-related pages
/// (Pre-Auth Status, Claims MIS) according to the authenticated user's login type and profile.
/// Replicates legacy page-load filter-binding logic, including synthetic "Select"/"All" placeholders.
/// </summary>
public sealed class GetClaimsOfficeFiltersService(IPreAuthRepository repository, ICurrentUser currentUser)
{
    private static readonly FrozenSet<string> RegionalOfficeLoginTypes = new[]
    {
        UserGroupCodes.RegionalOffice,
        UserGroupCodes.DivisionalOffice,
        UserGroupCodes.BranchOffice,
        UserGroupCodes.HeadOffice,
        PreAuthLoginTypes.Provincial,
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    private static readonly FrozenSet<string> BranchOfficeLoginTypes = new[]
    {
        UserGroupCodes.RegionalOffice,
        UserGroupCodes.DivisionalOffice,
        UserGroupCodes.BranchOffice,
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    public async Task<PreAuthFiltersResult> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var loginId = currentUser.LoginId;
        var (profile, companies) = await repository.GetBootstrapAsync(loginId, cancellationToken);

        IReadOnlyList<RegionalOfficeOption> regionalOffices = [];
        IReadOnlyList<BranchOfficeOption> branchOffices = [];

        if (RegionalOfficeLoginTypes.Contains(profile.LoginType))
        {
            regionalOffices = await repository.GetRegionalOfficesAsync(loginId, profile, cancellationToken);

            if (profile.LoginType.Equals(UserGroupCodes.HeadOffice, StringComparison.OrdinalIgnoreCase))
            {
                regionalOffices = [new RegionalOfficeOption("Select", "All"), .. regionalOffices];
            }

            if (BranchOfficeLoginTypes.Contains(profile.LoginType))
            {
                branchOffices = await repository.GetBranchOfficesAsync(loginId, profile, profile.RegionalOfficeCode, cancellationToken);
                branchOffices = WithAllOption(branchOffices);
            }
        }

        return new PreAuthFiltersResult(profile, companies, regionalOffices, branchOffices);
    }

    /// <summary>
    /// Legacy only adds the synthetic "All" branch-office option when the SP returned more than one row.
    /// </summary>
    internal static IReadOnlyList<BranchOfficeOption> WithAllOption(IReadOnlyList<BranchOfficeOption> branchOffices) =>
        branchOffices.Count > 1 ? [new BranchOfficeOption("All", "All", "All"), .. branchOffices] : branchOffices;
}
