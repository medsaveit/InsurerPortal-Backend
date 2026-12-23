namespace InsurerPortal.Application.Models.Claims;

public sealed record PreAuthFiltersResult(
    PreAuthProfile Profile,
    IReadOnlyList<CompanyOption> Companies,
    IReadOnlyList<RegionalOfficeOption> RegionalOffices,
    IReadOnlyList<BranchOfficeOption> BranchOffices);
