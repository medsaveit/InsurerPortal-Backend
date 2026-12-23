using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Infrastructure.Common;
using InsurerPortal.Infrastructure.Data;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Infrastructure.Repositories.Auth;

public sealed class MpPowerLoginRepository(IStoredProcedureRunner runner) : IMpPowerLoginRepository
{
    private sealed class Row
    {
        public object? LoginId { get; set; }
        public object? GrpLogin { get; set; }
        public object? InsComp { get; set; }
        public object? UserLevel { get; set; }
        public object? Branch { get; set; }
        public object? Authorise { get; set; }
        public object? PswChange { get; set; }
        public object? MobileNo { get; set; }
    }

    public async Task<PortalUserRecord?> FindUserAsync(string userName, string password, string companyCode, CancellationToken cancellationToken = default)
    {
        var rows = await runner.QueryAsync<Row>(
            StoredProcedures.Auth.ValidateUserMpPower,
            new { UserName = userName, UserPass = password, polno = companyCode },
            cancellationToken);

        var row = rows.FirstOrDefault();
        if (row is null)
        {
            return null;
        }

        return new PortalUserRecord(
            LoginId: LegacyValue.Text(row.LoginId),
            Group: LegacyValue.Text(row.GrpLogin),
            InsuranceCompany: LegacyValue.Text(row.InsComp),
            Level: LegacyValue.Text(row.UserLevel),
            Branch: LegacyValue.Text(row.Branch),
            IsAuthorised: LegacyValue.Flag(row.Authorise),
            PasswordChangeRequired: !LegacyValue.Flag(row.PswChange),
            MobileNo: LegacyValue.Text(row.MobileNo));
    }
}
