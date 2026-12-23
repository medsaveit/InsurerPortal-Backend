using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Infrastructure.Common;
using InsurerPortal.Infrastructure.Data;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Infrastructure.Repositories.Auth;

public sealed class LicCustomerLoginRepository(IStoredProcedureRunner runner) : ILicCustomerLoginRepository
{
    private const string CoveredPersonColumn = "sample-covered-person";

    public async Task<LicCustomerRecord?> FindAsync(string policyNumber, string dateOfBirth, CancellationToken cancellationToken = default)
    {
        var row = await runner.QueryFirstRowAsync(
            StoredProcedures.Auth.LicCustomerLogin,
            new { PolNo = policyNumber, birthdate = dateOfBirth },
            cancellationToken);

        if (row is null)
        {
            return null;
        }

        row.TryGetValue(CoveredPersonColumn, out var name);
        return new LicCustomerRecord(Convert.ToString(name)?.Trim() ?? string.Empty);
    }
}
