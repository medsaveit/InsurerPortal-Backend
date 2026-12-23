using InsurerPortal.Application.Interfaces.ClaimMis;
using InsurerPortal.Application.Models.ClaimMis;
using InsurerPortal.Application.Models.Claims;
using InsurerPortal.Infrastructure.Common;
using InsurerPortal.Infrastructure.Data;

namespace InsurerPortal.Infrastructure.Repositories.ClaimMis;

/// <summary>
/// Claims MIS search (legacy "CLAIM MIS" page) via usp_InsurerClaimStatus Flag='4' (detail),
/// '5' (summary) and '10' (policy dump). Flag='4'/'5' alias columns with spaces (e.g. "[File No]"),
/// which Dapper cannot bind to C# properties by convention, so rows are queried as untyped
/// (dynamic/IDictionary-backed) and read by exact column name via <see cref="ClaimMisValue"/>.
/// </summary>
public sealed class ClaimMisRepository(IStoredProcedureRunner runner) : IClaimMisRepository
{
    private const string DateFormat = "MM/dd/yyyy";
    private const string DetailFlag = "4";
    private const string SummaryFlag = "5";
    private const string PolicyDumpFlag = "10";

    public async Task<IReadOnlyList<ClaimDetailReceivedRecord>> SearchDetailReceivedAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        var rows = await QueryAsync(DetailFlag, ClaimMisClaimType.Received, loginId, profile, query, cancellationToken);

        return rows.Select(row => new ClaimDetailReceivedRecord(
            EmpCode: ClaimMisValue.Text(row, "Emp Code"),
            FileNo: ClaimMisValue.Text(row, "File No"),
            ClaimNo: ClaimMisValue.Text(row, "CLAIM NO"),
            IcClaimNo: ClaimMisValue.Text(row, "IC ClaimNo"),
            PolicyNo: ClaimMisValue.Text(row, "POLICY NO"),
            CardNo: ClaimMisValue.Text(row, "CARD NO"),
            PatientName: ClaimMisValue.Text(row, "PATIENT NAME"),
            ProposerName: ClaimMisValue.Text(row, "PROPOSER NAME"),
            AdmissionDate: ClaimMisValue.Date(row, "ADMISSION DATE"),
            DischargeDate: ClaimMisValue.Date(row, "DISCHARGE DATE"),
            Status: ClaimMisValue.Text(row, "STATUS"),
            AmountClaimed: ClaimMisValue.Decimal(row, "AMOUNT CLAIMED"),
            AmountApproved: ClaimMisValue.Decimal(row, "AMOUNT APPROVED"),
            ApprovedDate: ClaimMisValue.Date(row, "APPROVED DATE"),
            UtrDate: ClaimMisValue.Date(row, "UTR DATE"),
            UtrNo: ClaimMisValue.Text(row, "UTR NO."),
            Disease: ClaimMisValue.Text(row, "DISEASE"),
            Hospital: ClaimMisValue.Text(row, "HOSPITAL"),
            PolicyType: ClaimMisValue.Text(row, "Policy Type"),
            PolicyInceptionDate: ClaimMisValue.Date(row, "POLINCEPDT"),
            ClaimType: ClaimMisValue.Text(row, "ClaimType")))
            .ToList();
    }

    public async Task<IReadOnlyList<ClaimDetailApprovedRecord>> SearchDetailApprovedAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        var rows = await QueryAsync(DetailFlag, ClaimMisClaimType.Approved, loginId, profile, query, cancellationToken);

        return rows.Select(row => new ClaimDetailApprovedRecord(
            SrNo: ClaimMisValue.Int(row, "SRNo"),
            FileNo: ClaimMisValue.Text(row, "File No"),
            ClaimNo: ClaimMisValue.Text(row, "CLAIM NO"),
            IcClaimNo: ClaimMisValue.Text(row, "IC ClaimNo"),
            PolicyNo: ClaimMisValue.Text(row, "POLICY NO"),
            CardNo: ClaimMisValue.Text(row, "CARD NO"),
            PatientName: ClaimMisValue.Text(row, "PATIENT NAME"),
            ProposerName: ClaimMisValue.Text(row, "PROPOSER NAME"),
            AdmissionDate: ClaimMisValue.Date(row, "ADMISSION DATE"),
            DischargeDate: ClaimMisValue.Date(row, "DISCHARGE DATE"),
            Status: ClaimMisValue.Text(row, "STATUS"),
            ClaimAmount: ClaimMisValue.Decimal(row, "CLAIM AMOUNT"),
            ApprovedAmount: ClaimMisValue.Decimal(row, "APPROVED AMT"),
            ApprovedDate: ClaimMisValue.Date(row, "APPROVED DATE"),
            UtrDate: ClaimMisValue.Date(row, "UTR DATE"),
            UtrNo: ClaimMisValue.Text(row, "UTR NO."),
            Disease: ClaimMisValue.Text(row, "DISEASE"),
            Hospital: ClaimMisValue.Text(row, "HOSPITAL"),
            PolicyType: ClaimMisValue.Text(row, "Policy Type"),
            MemberCode: ClaimMisValue.Text(row, "memcode"),
            ClaimCodeNo: ClaimMisValue.Text(row, "claimcodeno")))
            .ToList();
    }

    public async Task<IReadOnlyList<ClaimDetailPendingRecord>> SearchDetailPendingAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        var rows = await QueryAsync(DetailFlag, ClaimMisClaimType.Pending, loginId, profile, query, cancellationToken);

        return rows.Select(row => new ClaimDetailPendingRecord(
            SrNo: ClaimMisValue.Int(row, "SRNo"),
            FileNo: ClaimMisValue.Text(row, "File No"),
            ClaimNo: ClaimMisValue.Text(row, "CLAIM NO"),
            IcClaimNo: ClaimMisValue.Text(row, "IC ClaimNo"),
            PolicyNo: ClaimMisValue.Text(row, "POLICY NO"),
            CardNo: ClaimMisValue.Text(row, "CARD NO"),
            PatientName: ClaimMisValue.Text(row, "PATIENT NAME"),
            ProposerName: ClaimMisValue.Text(row, "PROPOSER NAME"),
            AdmissionDate: ClaimMisValue.Date(row, "ADMISSION DATE"),
            DischargeDate: ClaimMisValue.Date(row, "DISCHARGE DATE"),
            Status: ClaimMisValue.Text(row, "STATUS"),
            // Legacy SP aliases this "CLAIM AMOUNTT" (double T) for the Pending branch only.
            ClaimAmount: ClaimMisValue.Decimal(row, "CLAIM AMOUNTT"),
            LiabilityAmount: ClaimMisValue.Decimal(row, "Liability Amt"),
            Disease: ClaimMisValue.Text(row, "DISEASE"),
            Hospital: ClaimMisValue.Text(row, "HOSPITAL"),
            PolicyType: ClaimMisValue.Text(row, "Policy Type"),
            MemberCode: ClaimMisValue.Text(row, "memcode"),
            ClaimCodeNo: ClaimMisValue.Text(row, "claimcodeno")))
            .ToList();
    }

    public async Task<IReadOnlyList<ClaimDetailReimbursementRecord>> SearchDetailReimbursementAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        var rows = await QueryAsync(DetailFlag, ClaimMisClaimType.ReimbursementIntimation, loginId, profile, query, cancellationToken);

        return rows.Select(row => new ClaimDetailReimbursementRecord(
            SrNo: ClaimMisValue.Int(row, "SRNo"),
            FileNo: ClaimMisValue.Text(row, "File No"),
            ClaimNo: ClaimMisValue.Text(row, "CLAIM NO"),
            IcClaimNo: ClaimMisValue.Text(row, "IC ClaimNo"),
            PolicyNo: ClaimMisValue.Text(row, "POLICY NO"),
            CardNo: ClaimMisValue.Text(row, "CARD NO"),
            PatientName: ClaimMisValue.Text(row, "PATIENT NAME"),
            ProposerName: ClaimMisValue.Text(row, "PROPOSER NAME"),
            AdmissionDate: ClaimMisValue.Date(row, "ADMISSION DATE"),
            DischargeDate: ClaimMisValue.Date(row, "DISCHARGE DATE"),
            Status: ClaimMisValue.Text(row, "STATUS"),
            AmountClaimed: ClaimMisValue.Decimal(row, "AMOUNT CLAIMED"),
            AmountApproved: ClaimMisValue.Decimal(row, "AMOUNT APPROVED"),
            ApprovedDate: ClaimMisValue.Date(row, "APPROVED DATE"),
            UtrDate: ClaimMisValue.Date(row, "UTR DATE"),
            UtrNo: ClaimMisValue.Text(row, "UTR NO."),
            Disease: ClaimMisValue.Text(row, "DISEASE"),
            Hospital: ClaimMisValue.Text(row, "HOSPITAL"),
            PolicyType: ClaimMisValue.Text(row, "Policy Type"),
            PolicyInceptionDate: ClaimMisValue.Date(row, "POLINCEPDT"),
            ClaimType: ClaimMisValue.Text(row, "ClaimType")))
            .ToList();
    }

    public async Task<IReadOnlyList<ClaimDetailRejectionRecord>> SearchDetailRejectionAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        var rows = await QueryAsync(DetailFlag, ClaimMisClaimType.Rejection, loginId, profile, query, cancellationToken);

        return rows.Select(row => new ClaimDetailRejectionRecord(
            SrNo: ClaimMisValue.Int(row, "SRNo"),
            FileNo: ClaimMisValue.Text(row, "File No"),
            ClaimNo: ClaimMisValue.Text(row, "CLAIM NO"),
            IcClaimNo: ClaimMisValue.Text(row, "IC ClaimNo"),
            PolicyNo: ClaimMisValue.Text(row, "POLICY NO"),
            CardNo: ClaimMisValue.Text(row, "CARD NO"),
            PatientName: ClaimMisValue.Text(row, "PATIENT NAME"),
            ProposerName: ClaimMisValue.Text(row, "PROPOSER NAME"),
            AdmissionDate: ClaimMisValue.Date(row, "ADMISSION DATE"),
            DischargeDate: ClaimMisValue.Date(row, "DISCHARGE DATE"),
            Status: ClaimMisValue.Text(row, "STATUS"),
            AmountClaimed: ClaimMisValue.Decimal(row, "AMOUNT CLAIMED"),
            AmountApproved: ClaimMisValue.Decimal(row, "AMOUNT APPROVED"),
            ApprovedDate: ClaimMisValue.Date(row, "APPROVED DATE"),
            UtrDate: ClaimMisValue.Date(row, "UTR DATE"),
            UtrNo: ClaimMisValue.Text(row, "UTR NO."),
            Disease: ClaimMisValue.Text(row, "DISEASE"),
            Hospital: ClaimMisValue.Text(row, "HOSPITAL"),
            PolicyType: ClaimMisValue.Text(row, "Policy Type"),
            // Legacy SP uses a different alias here ("Inception Date") than the other detail branches ("POLINCEPDT").
            PolicyInceptionDate: ClaimMisValue.Date(row, "Inception Date"),
            ClaimType: ClaimMisValue.Text(row, "ClaimType"),
            RejectionReason: ClaimMisValue.Text(row, "REJECTION REASON")))
            .ToList();
    }

    public async Task<IReadOnlyList<ClaimSummaryRecord>> SearchSummaryAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        var rows = await QueryAsync(SummaryFlag, query.ClaimType, loginId, profile, query, cancellationToken);

        return rows.Select(row => new ClaimSummaryRecord(
            SrNo: ClaimMisValue.Int(row, "SRNo"),
            BodoName: ClaimMisValue.Text(row, "BODO Name"),
            NoOfClaims: ClaimMisValue.Int(row, "No. of Claims"),
            ClaimAmount: ClaimMisValue.Decimal(row, "Claim Amount")))
            .ToList();
    }

    public async Task<IReadOnlyList<ClaimSummaryApprovedRecord>> SearchSummaryApprovedAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        var rows = await QueryAsync(SummaryFlag, ClaimMisClaimType.Approved, loginId, profile, query, cancellationToken);

        return rows.Select(row => new ClaimSummaryApprovedRecord(
            SrNo: ClaimMisValue.Int(row, "SRNo"),
            BodoName: ClaimMisValue.Text(row, "BODO Name"),
            NoOfClaims: ClaimMisValue.Int(row, "No. of Claims"),
            ClaimAmount: ClaimMisValue.Decimal(row, "Claim Amount"),
            ApproveAmount: ClaimMisValue.Decimal(row, "Approve Amount")))
            .ToList();
    }

    public async Task<IReadOnlyList<ClaimSummaryPendingRecord>> SearchSummaryPendingAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        var rows = await QueryAsync(SummaryFlag, ClaimMisClaimType.Pending, loginId, profile, query, cancellationToken);

        return rows.Select(row => new ClaimSummaryPendingRecord(
            SrNo: ClaimMisValue.Int(row, "SRNo"),
            BodoName: ClaimMisValue.Text(row, "BODO Name"),
            NoOfClaims: ClaimMisValue.Int(row, "No. of Claims"),
            ClaimAmount: ClaimMisValue.Decimal(row, "Claim Amount"),
            LiabilityAmount: ClaimMisValue.Decimal(row, "Liability Amount")))
            .ToList();
    }

    public async Task<IReadOnlyList<ClaimPolicyDumpRecord>> SearchPolicyDumpAsync(
        string loginId, PreAuthProfile profile, ClaimMisSearchQuery query, CancellationToken cancellationToken = default)
    {
        var parameters = CreateParameters(
            flag: PolicyDumpFlag,
            loginId: loginId,
            fromDate: query.FromDate.ToString(DateFormat, System.Globalization.CultureInfo.InvariantCulture),
            toDate: query.ToDate.ToString(DateFormat, System.Globalization.CultureInfo.InvariantCulture),
            bodo: query.BranchOfficeCode,
            ro: query.RegionalOfficeCode,
            companyCode: profile.CompanyCode,
            polNo: query.PolicyNo);

        var rawRows = await runner.QueryAsync<object>(StoredProcedures.Claims.InsurerClaimStatus, parameters, cancellationToken);
        var rows = rawRows.Select(ClaimMisValue.ToLookup).ToList();

        return rows.Select(row => new ClaimPolicyDumpRecord(
            PolicyStart: ClaimMisValue.Date(row, "Policy Start"),
            PolicyEnd: ClaimMisValue.Date(row, "Policy End"),
            FileNo: ClaimMisValue.Text(row, "FILE NO"),
            TpaClaimNo: ClaimMisValue.Text(row, "TPA CLAIM NO"),
            CardNo: ClaimMisValue.Text(row, "CARDNO"),
            PolicyNo: ClaimMisValue.Text(row, "Policy No"),
            PatientName: ClaimMisValue.Text(row, "Patient Name"),
            ProposerName: ClaimMisValue.Text(row, "PROPOSER NAME"),
            Relation: ClaimMisValue.Text(row, "RELATION"),
            Age: ClaimMisValue.Text(row, "AGE"),
            Gender: ClaimMisValue.Text(row, "GENDER"),
            ClaimEntryDate: ClaimMisValue.Date(row, "CLAIM_ENTRY_DATE"),
            DocumentsReceivedDate: ClaimMisValue.Date(row, "DOCUMENTS_REC_DATE"),
            AdmissionDate: ClaimMisValue.Date(row, "Admission date"),
            DischargeDate: ClaimMisValue.Date(row, "Discharge date"),
            Status: ClaimMisValue.Text(row, "STATUS"),
            ClaimAmount: ClaimMisValue.Decimal(row, "CLAIM AMT"),
            IncurredAmount: ClaimMisValue.Decimal(row, "incurred Amount"),
            Deduction: ClaimMisValue.Decimal(row, "Deduction"),
            ApprovedDate: ClaimMisValue.Date(row, "Approve DATE"),
            UtrNo: ClaimMisValue.Text(row, "UTR No"),
            UtrDate: ClaimMisValue.Date(row, "UTR Date"),
            Icd10CodeLevel1: ClaimMisValue.Text(row, "Icd 10 Codes Level 1"),
            Icd10CodeLevel2: ClaimMisValue.Text(row, "Icd 10 Codes Level 2"),
            Icd10CodeLevel3: ClaimMisValue.Text(row, "Icd 10 Codes Level 3"),
            Icd10DescriptionLevel1: ClaimMisValue.Text(row, "Icd 10 Code Description Level 1"),
            Icd10DescriptionLevel2: ClaimMisValue.Text(row, "Icd 10 Code Description Level 2"),
            Icd10DescriptionLevel3: ClaimMisValue.Text(row, "Icd 10 Code Description Level 3"),
            ClaimType: ClaimMisValue.Text(row, "CLAIM_TYPE"),
            Disease: ClaimMisValue.Text(row, "Disease"),
            HospitalName: ClaimMisValue.Text(row, "Hospital_NAME"),
            HospitalState: ClaimMisValue.Text(row, "HOSP_STATE"),
            HospitalCity: ClaimMisValue.Text(row, "HOSP_CITY"),
            HospitalStatus: ClaimMisValue.Text(row, "HOSP_STATUS"),
            RejectionDate: ClaimMisValue.Date(row, "REJECTION_DATE"),
            HospitalType: ClaimMisValue.Text(row, "HOSP_TYPE"),
            QueryRemarks: ClaimMisValue.Text(row, "QUERY_REMARKS"),
            RejectionReason: ClaimMisValue.Text(row, "REJECTION_REASON"),
            DeductionRemarks: ClaimMisValue.Text(row, "DED_REMARKS"),
            SumInsured: ClaimMisValue.Decimal(row, "SUM_INSURED")))
            .ToList();
    }

    /// <summary>Shared query path for Flag='4' (detail) and Flag='5' (summary) branches.</summary>
    private async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> QueryAsync(
        string flag,
        string searchType,
        string loginId,
        PreAuthProfile profile,
        ClaimMisSearchQuery query,
        CancellationToken cancellationToken)
    {
        // Legacy quirk: RO parameter expects only first 2 chars (e.g. "21" from "210000"), not full code,
        // unless it's literally "All". Matches old code: DrpROList.SelectedItem.Text.Substring(0, 2).
        var ro = query.RegionalOfficeCode != "All" && !string.IsNullOrWhiteSpace(query.RegionalOfficeCode)
            ? query.RegionalOfficeCode.Substring(0, Math.Min(2, query.RegionalOfficeCode.Length))
            : query.RegionalOfficeCode;

        var parameters = CreateParameters(
            flag: flag,
            searchType: searchType,
            loginId: loginId,
            fromDate: query.FromDate.ToString(DateFormat, System.Globalization.CultureInfo.InvariantCulture),
            toDate: query.ToDate.ToString(DateFormat, System.Globalization.CultureInfo.InvariantCulture),
            bodo: query.BranchOfficeCode,
            ro: ro,
            loginType: profile.LoginType,
            companyCode: profile.CompanyCode,
            brid: profile.Brid,
            planId: profile.PlanId);

        Console.WriteLine(
            $"[ClaimMis DEBUG] Flag={flag} SearchType={searchType} loginid={loginId} " +
            $"Fromdt={query.FromDate.ToString(DateFormat, System.Globalization.CultureInfo.InvariantCulture)} " +
            $"Todt={query.ToDate.ToString(DateFormat, System.Globalization.CultureInfo.InvariantCulture)} " +
            $"BODO={query.BranchOfficeCode} RO={ro} LoginType={profile.LoginType} " +
            $"CompanyCode={profile.CompanyCode} BRID={profile.Brid} PLANID={profile.PlanId}");

        var rawRows = await runner.QueryAsync<object>(StoredProcedures.Claims.InsurerClaimStatus, parameters, cancellationToken);
        return rawRows.Select(ClaimMisValue.ToLookup).ToList();
    }

    /// <summary>Builds stored procedure parameters for usp_InsurerClaimStatus (legacy 13-parameter signature).</summary>
    private static object CreateParameters(
        string flag,
        string loginId,
        string searchBy = "",
        string searchType = "",
        string fromDate = "",
        string toDate = "",
        string bodo = "",
        string ro = "",
        string loginType = "",
        string companyCode = "",
        string brid = "",
        string planId = "",
        string polNo = "") => new
        {
            Flag = flag,
            SearchBy = searchBy,
            SearchType = searchType,
            Fromdt = fromDate,
            Todt = toDate,
            BODO = bodo,
            loginid = loginId,
            RO = ro,
            LoginType = loginType,
            CompanyCode = companyCode,
            BRID = brid,
            PLANID = planId,
            PolNo = polNo,
        };
}
