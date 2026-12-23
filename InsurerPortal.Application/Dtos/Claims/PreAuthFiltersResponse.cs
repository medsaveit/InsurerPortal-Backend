namespace InsurerPortal.Application.Dtos.Claims;

public sealed record PreAuthFiltersResponse(
    string LoginType,
    IReadOnlyList<OptionItem> Companies,
    IReadOnlyList<OptionItem> RegionalOffices,
    IReadOnlyList<BranchOfficeItem> BranchOffices);

public sealed record OptionItem(string Label, string Value);

public sealed record BranchOfficeItem(string Label, string Value, string Brid);
