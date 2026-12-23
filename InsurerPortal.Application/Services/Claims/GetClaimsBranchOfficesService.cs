using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Claims;
using InsurerPortal.Application.Models.Claims;

namespace InsurerPortal.Application.Services.Claims;

/// <summary>
/// Fetches branch office options when a user changes the selected regional office during Claims-related searches
/// (Pre-Auth Status, Claims MIS). Unlike initial filter population, always prepends a synthetic "All" option
/// when results are non-empty, matching the legacy dropdown-change handler's behavior.
/// </summary>
public sealed class GetClaimsBranchOfficesService(IPreAuthRepository repository, ICurrentUser currentUser)
{
    public async Task<IReadOnlyList<BranchOfficeOption>> ExecuteAsync(
        string regionalOfficeCode,
        CancellationToken cancellationToken = default)
    {
        var loginId = currentUser.LoginId;
        var bootstrap = await repository.GetBootstrapAsync(loginId, cancellationToken);
        var branchOffices = await repository.GetBranchOfficesAsync(loginId, bootstrap.Profile, regionalOfficeCode, cancellationToken);

        // Legacy's RO-change handler always prepends "All", unlike the initial page-load bind.
        return branchOffices.Count > 0
            ? [new BranchOfficeOption("All", "All", "All"), .. branchOffices]
            : branchOffices;
    }
}
