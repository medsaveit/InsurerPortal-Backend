using System.Globalization;
using InsurerPortal.Application.Interfaces.Claims;
using InsurerPortal.Application.Models.Claims;
using InsurerPortal.Infrastructure.Common;
using InsurerPortal.Infrastructure.Data;

namespace InsurerPortal.Infrastructure.Repositories.Claims;

public sealed class PreAuthRepository(IStoredProcedureRunner runner) : IPreAuthRepository
{
    private const string DateFormat = "MM/dd/yyyy";

    private sealed class CompanyRow
    {
        public object? Companyname { get; set; }
        public object? ParentCompCode { get; set; }
    }

    private sealed class ProfileRow
    {
        public object? Sector { get; set; }
        public object? Inscomp { get; set; }
        public object? Grplogin { get; set; }
        public object? Bodocode { get; set; }
        public object? RO { get; set; }
        public object? DO { get; set; }
        public object? BO { get; set; }
        public object? BRANCH { get; set; }
        public object? PlanId { get; set; }
    }

    private sealed class RegionalOfficeRow
    {
        public object? RONAME { get; set; }
        public object? Offcode { get; set; }
    }

    private sealed class BranchOfficeRow
    {
        public object? BODOCNAME { get; set; }
    }

    private sealed class ClaimAuditRow
    {
        public object? FILENO { get; set; }
        public object? ICCLAIMNO { get; set; }
        public object? POLNO { get; set; }
        public object? CARDNO { get; set; }
        public object? MEMNAME { get; set; }
        public object? ADMINDATE { get; set; }
        public object? NPNAME { get; set; }
        public object? ESTCOST { get; set; }
        public object? NETAMT { get; set; }
        public object? DEDUCTION { get; set; }
        public object? Claimstatus { get; set; }
        public object? CLAIMFLOATCODE { get; set; }
        public object? memcode { get; set; }
        public object? claimcodeno { get; set; }
        public object? NPCODE { get; set; }
    }

    private sealed class PreAuthRow
    {
        public object? Fcdt { get; set; }
        public object? Fileno { get; set; }
        public object? Polno { get; set; }
        public object? Status { get; set; }
        public object? EMPCODE { get; set; }
        public object? Cardno { get; set; }
        public object? Memname { get; set; }
        public object? Propname { get; set; }
        public object? Aamount { get; set; }
        public object? Appdate { get; set; }
        public object? Admindate { get; set; }
        public object? Npname { get; set; }
        public object? Careaddress { get; set; }
        public object? Diseases { get; set; }
        public object? Codeno { get; set; }
        public object? Memcode { get; set; }
        public object? Furcl { get; set; }
    }

    public async Task<PreAuthBootstrap> GetBootstrapAsync(string loginId, CancellationToken cancellationToken = default)
    {
        var parameters = CreateParameters(flag: "1", loginId: loginId);

        return await runner.QueryMultipleAsync(
            StoredProcedures.Claims.InsurerClaimStatus,
            parameters,
            async reader =>
            {
                var companyRows = await reader.ReadAsync<CompanyRow>();
                var profileRow = await reader.ReadSingleOrDefaultAsync<ProfileRow>();

                var companies = companyRows
                    .Select(r => new CompanyOption(PreAuthValue.Text(r.Companyname), PreAuthValue.Code(r.ParentCompCode)))
                    .ToList();

                var profile = new PreAuthProfile(
                    LoginType: PreAuthValue.Code(profileRow?.Grplogin),
                    CompanyCode: PreAuthValue.Code(profileRow?.Inscomp),
                    Bodo: PreAuthValue.Code(profileRow?.Bodocode),
                    RegionalOfficeCode: PreAuthValue.Code(profileRow?.RO),
                    DivisionalOfficeCode: PreAuthValue.Code(profileRow?.DO),
                    BranchOfficeCode: PreAuthValue.Code(profileRow?.BO),
                    Brid: PreAuthValue.Code(profileRow?.BRANCH),
                    PlanId: PreAuthValue.Text(profileRow?.PlanId),
                    Sector: PreAuthValue.Text(profileRow?.Sector));

                return new PreAuthBootstrap(profile, companies);
            },
            cancellationToken);
    }

    public async Task<IReadOnlyList<RegionalOfficeOption>> GetRegionalOfficesAsync(
        string loginId,
        PreAuthProfile profile,
        CancellationToken cancellationToken = default)
    {
        var parameters = CreateParameters(
            flag: "2",
            loginId: loginId,
            bodo: profile.Bodo,
            ro: profile.RegionalOfficeCode,
            loginType: profile.LoginType,
            companyCode: profile.CompanyCode,
            brid: profile.Brid);

        var rows = await runner.QueryAsync<RegionalOfficeRow>(StoredProcedures.Claims.InsurerClaimStatus, parameters, cancellationToken);

        return rows
            .Select(r => new RegionalOfficeOption(PreAuthValue.Text(r.RONAME), PreAuthValue.Code(r.Offcode)))
            .ToList();
    }

    public async Task<IReadOnlyList<BranchOfficeOption>> GetBranchOfficesAsync(
        string loginId,
        PreAuthProfile profile,
        string regionalOfficeCode,
        CancellationToken cancellationToken = default)
    {
        var parameters = CreateParameters(
            flag: "3",
            loginId: loginId,
            bodo: profile.Bodo,
            ro: regionalOfficeCode,
            loginType: profile.LoginType,
            companyCode: profile.CompanyCode,
            brid: profile.Brid);

        var rows = await runner.QueryAsync<BranchOfficeRow>(StoredProcedures.Claims.InsurerClaimStatus, parameters, cancellationToken);

        return rows
            .Select(r => ParseBranchOffice(PreAuthValue.Text(r.BODOCNAME)))
            .Where(option => option is not null)
            .Select(option => option!)
            .ToList();
    }

    public async Task<IReadOnlyList<PreAuthRecord>> SearchAsync(
        string loginId,
        PreAuthProfile profile,
        PreAuthSearchQuery query,
        CancellationToken cancellationToken = default)
    {
        // Legacy quirk: RO parameter expects only first 2 chars (e.g. "21" from "210000"), not full code,
        // unless it's literally "All". Matches old code: DrpROList.SelectedItem.Text.Substring(0, 2).
        var ro = query.RegionalOfficeCode != "All" && !string.IsNullOrWhiteSpace(query.RegionalOfficeCode)
            ? query.RegionalOfficeCode.Substring(0, Math.Min(2, query.RegionalOfficeCode.Length))
            : query.RegionalOfficeCode;

        var parameters = CreateParameters(
            flag: "8",
            loginId: loginId,
            fromDate: query.FromDate.ToString(DateFormat, CultureInfo.InvariantCulture),
            toDate: query.ToDate.ToString(DateFormat, CultureInfo.InvariantCulture),
            bodo: query.BranchOfficeCode,
            ro: ro,
            loginType: profile.LoginType,
            companyCode: profile.CompanyCode,
            brid: profile.Brid,
            planId: profile.PlanId);

        var rows = await runner.QueryAsync<PreAuthRow>(StoredProcedures.Claims.InsurerClaimStatus, parameters, cancellationToken);

        return rows.Select(r => new PreAuthRecord(
            FileNo: PreAuthValue.Text(r.Fileno),
            IntimationDate: PreAuthValue.Date(r.Fcdt),
            PolicyNo: PreAuthValue.Text(r.Polno),
            Status: PreAuthValue.Text(r.Status),
            EmpCode: PreAuthValue.Text(r.EMPCODE),
            CardNo: PreAuthValue.Text(r.Cardno),
            PatientName: PreAuthValue.Text(r.Memname),
            ProposerName: PreAuthValue.Text(r.Propname),
            ApprovedAmount: PreAuthValue.Decimal(r.Aamount),
            ApprovedDate: PreAuthValue.Date(r.Appdate),
            AdmissionDate: PreAuthValue.Date(r.Admindate),
            HospitalName: PreAuthValue.Text(r.Npname),
            HospitalAddress: PreAuthValue.Text(r.Careaddress),
            Disease: PreAuthValue.Text(r.Diseases),
            CodeNo: PreAuthValue.Text(r.Codeno),
            MemberCode: PreAuthValue.Text(r.Memcode),
            IsFurcl: PreAuthValue.Boolean(r.Furcl)))
            .ToList();
    }

    /// <summary>
    /// Flag='3' returns a single display column "brid : offcode : sname" (no separate value column
    /// exists in the stored procedure). Parsed once here so callers get structured fields instead of
    /// re-splitting display text, as the legacy page did.
    /// </summary>
    private static BranchOfficeOption? ParseBranchOffice(string bodocname)
    {
        var parts = bodocname.Split(" : ", 3, StringSplitOptions.TrimEntries);
        return parts.Length == 3
            ? new BranchOfficeOption(Name: parts[2], Code: parts[1], Brid: parts[0])
            : null;
    }

    /// <summary>
    /// Builds stored procedure parameters for usp_InsurerClaimStatus.
    /// Uses the legacy 13-parameter signature to match the SP's exact expectations.
    /// </summary>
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

    /// <summary>
    /// Claims Audit search (legacy InsurerPages/ViewClaimDoc.aspx) via Usp_getInsurerClaimDetail.
    /// Unlike usp_InsurerClaimStatus, this SP's result columns are plain identifiers (no spaces), so
    /// rows are read through a typed row class instead of a dictionary lookup; columns stay
    /// <c>object?</c> because MIMSFINAPP1000 is LEFT OUTER JOINed, so NETAMT/DEDUCTION can be NULL.
    /// </summary>
    public async Task<IReadOnlyList<ClaimAuditRecord>> SearchClaimAuditAsync(
        string loginId,
        string loginType,
        string searchValue,
        ClaimAuditSearchType searchType,
        CancellationToken cancellationToken = default)
    {
        var parameters = new
        {
            FileNo = searchValue,
            Flag = ToClaimAuditFlag(searchType),
            LoginID = loginId,
            LoginType = loginType,
        };

        var rows = await runner.QueryAsync<ClaimAuditRow>(
            StoredProcedures.Claims.GetInsurerClaimDetail, parameters, cancellationToken);

        return rows.Select(row => new ClaimAuditRecord(
            FileNo: PreAuthValue.Text(row.FILENO),
            IcClaimNo: PreAuthValue.Text(row.ICCLAIMNO),
            PolicyNo: PreAuthValue.Text(row.POLNO),
            CardNo: PreAuthValue.Text(row.CARDNO),
            MemberName: PreAuthValue.Text(row.MEMNAME),
            AdmissionDate: PreAuthValue.Date(row.ADMINDATE),
            HospitalName: PreAuthValue.Text(row.NPNAME),
            ClaimedAmount: PreAuthValue.Decimal(row.ESTCOST),
            ApprovedAmount: PreAuthValue.Decimal(row.NETAMT),
            Deduction: PreAuthValue.Decimal(row.DEDUCTION),
            ClaimStatus: PreAuthValue.Text(row.Claimstatus),
            ClaimFloatCode: PreAuthValue.Text(row.CLAIMFLOATCODE),
            MemberCode: PreAuthValue.Text(row.memcode),
            ClaimCodeNo: PreAuthValue.Text(row.claimcodeno),
            NpCode: PreAuthValue.Text(row.NPCODE)))
            .ToList();
    }

    private static string ToClaimAuditFlag(ClaimAuditSearchType searchType) => searchType switch
    {
        ClaimAuditSearchType.FileNo => "0",
        ClaimAuditSearchType.PolicyNo => "1",
        ClaimAuditSearchType.IcClaimNo => "2",
        _ => throw new ArgumentOutOfRangeException(nameof(searchType), searchType, "Unknown Claims Audit search type."),
    };
}
