namespace InsurerPortal.Application.Models.Claims;

/// <summary>
/// One claim row from the legacy "Claims Audit" page (InsurerPages/ViewClaimDoc.aspx), sourced from
/// Usp_getInsurerClaimDetail. Amount/date fields are formatted strings, matching the legacy grid's
/// display values and the convention used by <see cref="Infrastructure.Repositories.Claims.PreAuthValue"/>.
/// </summary>
public sealed record ClaimAuditRecord(
    string FileNo,
    string IcClaimNo,
    string PolicyNo,
    string CardNo,
    string MemberName,
    string AdmissionDate,
    string HospitalName,
    string ClaimedAmount,
    string ApprovedAmount,
    string Deduction,
    string ClaimStatus,
    string ClaimFloatCode,
    string MemberCode,
    string ClaimCodeNo,
    string NpCode);
