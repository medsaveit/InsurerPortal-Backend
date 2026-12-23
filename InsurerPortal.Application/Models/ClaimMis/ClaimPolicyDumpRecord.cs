namespace InsurerPortal.Application.Models.ClaimMis;

/// <summary>
/// Flag='10' (Claims Dump By Policy No). Single UNION of cashless and reimbursement claims for one
/// policy; ClaimType in the request is ignored, matching the legacy SP (which never reads @SearchType
/// in this branch).
/// </summary>
public sealed record ClaimPolicyDumpRecord(
    string PolicyStart,
    string PolicyEnd,
    string FileNo,
    string TpaClaimNo,
    string CardNo,
    string PolicyNo,
    string PatientName,
    string ProposerName,
    string Relation,
    string Age,
    string Gender,
    string ClaimEntryDate,
    string DocumentsReceivedDate,
    string AdmissionDate,
    string DischargeDate,
    string Status,
    string ClaimAmount,
    string IncurredAmount,
    string Deduction,
    string ApprovedDate,
    string UtrNo,
    string UtrDate,
    string Icd10CodeLevel1,
    string Icd10CodeLevel2,
    string Icd10CodeLevel3,
    string Icd10DescriptionLevel1,
    string Icd10DescriptionLevel2,
    string Icd10DescriptionLevel3,
    string ClaimType,
    string Disease,
    string HospitalName,
    string HospitalState,
    string HospitalCity,
    string HospitalStatus,
    string RejectionDate,
    string HospitalType,
    string QueryRemarks,
    string RejectionReason,
    string DeductionRemarks,
    string SumInsured);
