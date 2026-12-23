namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>Flag='4', SearchType='St' (Claims Approved).</summary>
public sealed record ClaimDetailApprovedRecord(
    int SrNo,
    string FileNo,
    string ClaimNo,
    string IcClaimNo,
    string PolicyNo,
    string CardNo,
    string PatientName,
    string ProposerName,
    string AdmissionDate,
    string DischargeDate,
    string Status,
    string ClaimAmount,
    string ApprovedAmount,
    string ApprovedDate,
    string UtrDate,
    string UtrNo,
    string Disease,
    string Hospital,
    string PolicyType,
    string MemberCode,
    string ClaimCodeNo);
