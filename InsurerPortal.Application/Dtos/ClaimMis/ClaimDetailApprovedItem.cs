namespace InsurerPortal.Application.Dtos.ClaimMis;

public sealed record ClaimDetailApprovedItem(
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
