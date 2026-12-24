namespace InsurerPortal.Application.Dtos.Claims;

public sealed record ClaimAuditSearchResponse(IReadOnlyList<ClaimAuditItem> Records);

public sealed record ClaimAuditItem(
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
    string MemberCode,
    string ClaimCodeNo);
