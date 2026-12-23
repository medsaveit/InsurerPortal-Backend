using InsurerPortal.Application.Models;
using InsurerPortal.Application.Dtos.Claims;
using InsurerPortal.Application.Dtos.ClaimMis;
using InsurerPortal.Application.Models.ClaimMis;
using InsurerPortal.Application.Models.Claims;
using InsurerPortal.Application.Services.ClaimMis;
using InsurerPortal.Application.Services.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InsurerPortal.Api.Controllers.ClaimMis;

//[ApiController]
//[Authorize]
//[Route("api/v1/claims/mis")]
//public sealed class ClaimMisController(
//    GetClaimsOfficeFiltersService filtersService,
//    GetClaimsBranchOfficesService branchOfficesService,
//    SearchClaimMisService searchService) : ControllerBase
//{
//    [HttpGet("filters")]
//    public async Task<ActionResult<ApiResponse<PreAuthFiltersResponse>>> GetFilters(CancellationToken cancellationToken)
//    {
//        var result = await filtersService.ExecuteAsync(cancellationToken);
//        return Ok(ApiResponse<PreAuthFiltersResponse>.Success(ToFiltersResponse(result)));
//    }

//    [HttpGet("branch-offices")]
//    public async Task<ActionResult<ApiResponse<PreAuthBranchOfficesResponse>>> GetBranchOffices(
//        [FromQuery] string regionalOfficeCode,
//        CancellationToken cancellationToken)
//    {
//        var branchOffices = await branchOfficesService.ExecuteAsync(regionalOfficeCode, cancellationToken);
//        var response = new PreAuthBranchOfficesResponse(branchOffices.Select(ToBranchOfficeItem).ToList());
//        return Ok(ApiResponse<PreAuthBranchOfficesResponse>.Success(response));
//    }

//    [HttpPost("search")]
//    public async Task<ActionResult<ApiResponse<ClaimMisSearchResponse>>> Search(
//        [FromBody] ClaimMisSearchRequest request,
//        CancellationToken cancellationToken)
//    {
//        var result = await searchService.ExecuteAsync(ToQuery(request), cancellationToken);
//        var response = ToResponse(result);

//        return IsEmpty(response)
//            ? Ok(ApiResponse<ClaimMisSearchResponse>.Success(response, "No record found according to your search criteria."))
//            : Ok(ApiResponse<ClaimMisSearchResponse>.Success(response));
//    }

//    private static ClaimMisSearchQuery ToQuery(ClaimMisSearchRequest request) => new(
//        request.ReportType,
//        request.ClaimType,
//        request.FromDate,
//        request.ToDate,
//        request.RegionalOfficeCode,
//        request.BranchOfficeCode,
//        request.PolicyNo);

//    private static PreAuthFiltersResponse ToFiltersResponse(PreAuthFiltersResult result) => new(
//        result.Profile.LoginType,
//        result.Companies.Select(c => new OptionItem(c.Name, c.Code)).ToList(),
//        result.RegionalOffices.Select(ro => new OptionItem(ro.Name, ro.Code)).ToList(),
//        result.BranchOffices.Select(ToBranchOfficeItem).ToList());

//    private static BranchOfficeItem ToBranchOfficeItem(BranchOfficeOption option) =>
//        new(option.Name, option.Code, option.Brid);

//    private static ClaimMisSearchResponse ToResponse(ClaimMisSearchResult result) => new(
//        DetailReceived: result.DetailReceived?.Select(r => new ClaimDetailReceivedItem(
//            r.EmpCode, r.FileNo, r.ClaimNo, r.IcClaimNo, r.PolicyNo, r.CardNo, r.PatientName, r.ProposerName,
//            r.AdmissionDate, r.DischargeDate, r.Status, r.AmountClaimed, r.AmountApproved, r.ApprovedDate,
//            r.UtrDate, r.UtrNo, r.Disease, r.Hospital, r.PolicyType, r.PolicyInceptionDate, r.ClaimType)).ToList(),

//        DetailApproved: result.DetailApproved?.Select(r => new ClaimDetailApprovedItem(
//            r.SrNo, r.FileNo, r.ClaimNo, r.IcClaimNo, r.PolicyNo, r.CardNo, r.PatientName, r.ProposerName,
//            r.AdmissionDate, r.DischargeDate, r.Status, r.ClaimAmount, r.ApprovedAmount, r.ApprovedDate,
//            r.UtrDate, r.UtrNo, r.Disease, r.Hospital, r.PolicyType, r.MemberCode, r.ClaimCodeNo)).ToList(),

//        DetailPending: result.DetailPending?.Select(r => new ClaimDetailPendingItem(
//            r.SrNo, r.FileNo, r.ClaimNo, r.IcClaimNo, r.PolicyNo, r.CardNo, r.PatientName, r.ProposerName,
//            r.AdmissionDate, r.DischargeDate, r.Status, r.ClaimAmount, r.LiabilityAmount, r.Disease, r.Hospital,
//            r.PolicyType, r.MemberCode, r.ClaimCodeNo)).ToList(),

//        DetailReimbursement: result.DetailReimbursement?.Select(r => new ClaimDetailReimbursementItem(
//            r.SrNo, r.FileNo, r.ClaimNo, r.IcClaimNo, r.PolicyNo, r.CardNo, r.PatientName, r.ProposerName,
//            r.AdmissionDate, r.DischargeDate, r.Status, r.AmountClaimed, r.AmountApproved, r.ApprovedDate,
//            r.UtrDate, r.UtrNo, r.Disease, r.Hospital, r.PolicyType, r.PolicyInceptionDate, r.ClaimType)).ToList(),

//        DetailRejection: result.DetailRejection?.Select(r => new ClaimDetailRejectionItem(
//            r.SrNo, r.FileNo, r.ClaimNo, r.IcClaimNo, r.PolicyNo, r.CardNo, r.PatientName, r.ProposerName,
//            r.AdmissionDate, r.DischargeDate, r.Status, r.AmountClaimed, r.AmountApproved, r.ApprovedDate,
//            r.UtrDate, r.UtrNo, r.Disease, r.Hospital, r.PolicyType, r.PolicyInceptionDate, r.ClaimType,
//            r.RejectionReason)).ToList(),

//        Summary: result.Summary?.Select(r => new ClaimSummaryItem(
//            r.SrNo, r.BodoName, r.NoOfClaims, r.ClaimAmount)).ToList(),

//        SummaryApproved: result.SummaryApproved?.Select(r => new ClaimSummaryApprovedItem(
//            r.SrNo, r.BodoName, r.NoOfClaims, r.ClaimAmount, r.ApproveAmount)).ToList(),

//        SummaryPending: result.SummaryPending?.Select(r => new ClaimSummaryPendingItem(
//            r.SrNo, r.BodoName, r.NoOfClaims, r.ClaimAmount, r.LiabilityAmount)).ToList(),

//        PolicyDump: result.PolicyDump?.Select(r => new ClaimPolicyDumpItem(
//            r.PolicyStart, r.PolicyEnd, r.FileNo, r.TpaClaimNo, r.CardNo, r.PolicyNo, r.PatientName, r.ProposerName,
//            r.Relation, r.Age, r.Gender, r.ClaimEntryDate, r.DocumentsReceivedDate, r.AdmissionDate, r.DischargeDate,
//            r.Status, r.ClaimAmount, r.IncurredAmount, r.Deduction, r.ApprovedDate, r.UtrNo, r.UtrDate,
//            r.Icd10CodeLevel1, r.Icd10CodeLevel2, r.Icd10CodeLevel3, r.Icd10DescriptionLevel1, r.Icd10DescriptionLevel2,
//            r.Icd10DescriptionLevel3, r.ClaimType, r.Disease, r.HospitalName, r.HospitalState, r.HospitalCity,
//            r.HospitalStatus, r.RejectionDate, r.HospitalType, r.QueryRemarks, r.RejectionReason, r.DeductionRemarks,
//            r.SumInsured)).ToList());

//    private static bool IsEmpty(ClaimMisSearchResponse response) =>
//        (response.DetailReceived?.Count ?? 0) == 0 &&
//        (response.DetailApproved?.Count ?? 0) == 0 &&
//        (response.DetailPending?.Count ?? 0) == 0 &&
//        (response.DetailReimbursement?.Count ?? 0) == 0 &&
//        (response.DetailRejection?.Count ?? 0) == 0 &&
//        (response.Summary?.Count ?? 0) == 0 &&
//        (response.SummaryApproved?.Count ?? 0) == 0 &&
//        (response.SummaryPending?.Count ?? 0) == 0 &&
//        (response.PolicyDump?.Count ?? 0) == 0;
//}
