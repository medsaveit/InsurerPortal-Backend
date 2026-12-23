namespace InsurerPortal.Application.Dtos.Claims;

public sealed record PreAuthBranchOfficesResponse(IReadOnlyList<BranchOfficeItem> BranchOffices);
