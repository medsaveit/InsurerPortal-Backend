using InsurerPortal.Application.Models;
using InsurerPortal.Application.Dtos.Claims;
using InsurerPortal.Application.Models.Claims;
using InsurerPortal.Application.Services.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InsurerPortal.Api.Controllers.Claims;

[ApiController]
[Authorize]
[Route("api/v1/claims/pre-auth")]
public sealed class PreAuthController(
    GetClaimsOfficeFiltersService filtersService,
    GetClaimsBranchOfficesService branchOfficesService,
    SearchPreAuthService searchService,
    ExportPreAuthService exportService) : ControllerBase
{
    [HttpGet("filters")]
    public async Task<ActionResult<ApiResponse<PreAuthFiltersResponse>>> GetFilters(CancellationToken cancellationToken)
    {
        var result = await filtersService.ExecuteAsync(cancellationToken);
        return Ok(ApiResponse<PreAuthFiltersResponse>.Success(ToResponse(result)));
    }

    [HttpGet("branch-offices")]
    public async Task<ActionResult<ApiResponse<PreAuthBranchOfficesResponse>>> GetBranchOffices(
        [FromQuery] string regionalOfficeCode,
        CancellationToken cancellationToken)
    {
        var branchOffices = await branchOfficesService.ExecuteAsync(regionalOfficeCode, cancellationToken);
        var response = new PreAuthBranchOfficesResponse(branchOffices.Select(ToBranchOfficeItem).ToList());
        return Ok(ApiResponse<PreAuthBranchOfficesResponse>.Success(response));
    }

    [HttpPost("search")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PreAuthRecordItem>>>> Search(
        [FromBody] PreAuthSearchRequest request,
        CancellationToken cancellationToken)
    {
        var records = await searchService.ExecuteAsync(ToQuery(request), cancellationToken);
        var items = records.Select(ToRecordItem).ToList();

        return items.Count == 0
            ? Ok(ApiResponse<IReadOnlyList<PreAuthRecordItem>>.Success(items, "No record found according to your search criteria."))
            : Ok(ApiResponse<IReadOnlyList<PreAuthRecordItem>>.Success(items));
    }

    [HttpPost("export")]
    public async Task<IActionResult> Export([FromBody] PreAuthSearchRequest request, CancellationToken cancellationToken)
    {
        var excelBytes = await exportService.ExecuteAsync(ToQuery(request), cancellationToken);
        return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PreAuthStatus.xlsx");
    }

    [HttpPost("audit/search")]
    public async Task<ActionResult<ApiResponse<ClaimAuditSearchResponse>>> SearchClaimAudit(
        [FromBody] ClaimAuditSearchRequest request,
        CancellationToken cancellationToken)
    {
        var records = await searchService.ExecuteClaimAuditAsync(request.SearchValue, request.SearchType, cancellationToken);
        var response = new ClaimAuditSearchResponse(records.Select(ToClaimAuditItem).ToList());

        return response.Records.Count == 0
            ? Ok(ApiResponse<ClaimAuditSearchResponse>.Success(response, "No record found for given search criteria."))
            : Ok(ApiResponse<ClaimAuditSearchResponse>.Success(response));
    }

    private static ClaimAuditItem ToClaimAuditItem(ClaimAuditRecord record) => new(
        record.FileNo,
        record.IcClaimNo,
        record.PolicyNo,
        record.CardNo,
        record.MemberName,
        record.AdmissionDate,
        record.HospitalName,
        record.ClaimedAmount,
        record.ApprovedAmount,
        record.Deduction,
        record.ClaimStatus,
        record.MemberCode,
        record.ClaimCodeNo);

    private static PreAuthSearchQuery ToQuery(PreAuthSearchRequest request) =>
        new(request.FromDate, request.ToDate, request.RegionalOfficeCode, request.BranchOfficeCode);

    private static PreAuthFiltersResponse ToResponse(PreAuthFiltersResult result) => new(
        result.Profile.LoginType,
        result.Companies.Select(c => new OptionItem(c.Name, c.Code)).ToList(),
        result.RegionalOffices.Select(ro => new OptionItem(ro.Name, ro.Code)).ToList(),
        result.BranchOffices.Select(ToBranchOfficeItem).ToList());

    private static BranchOfficeItem ToBranchOfficeItem(BranchOfficeOption option) =>
        new(option.Name, option.Code, option.Brid);

    private static PreAuthRecordItem ToRecordItem(PreAuthRecord record) => new(
        record.FileNo,
        record.IntimationDate,
        record.PolicyNo,
        record.Status,
        record.EmpCode,
        record.CardNo,
        record.PatientName,
        record.ProposerName,
        record.ApprovedAmount,
        record.ApprovedDate,
        record.AdmissionDate,
        record.HospitalName,
        record.HospitalAddress,
        record.Disease,
        record.CodeNo,
        record.MemberCode,
        record.IsFurcl);
}
