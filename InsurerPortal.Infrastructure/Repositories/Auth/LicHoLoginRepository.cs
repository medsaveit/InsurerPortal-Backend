using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Infrastructure.Data;
using InsurerPortal.Infrastructure.Common;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Infrastructure.Repositories.Auth;

public sealed class LicHoLoginRepository(IStoredProcedureRunner runner) : ILicHoLoginRepository
{
    
    private sealed class Row
    {
        public string? BODOCODE { get; set; }
        public string? GRPLOGIN { get; set; }
    }

    public async Task<LicHoUserRecord?> FindUserAsync(string userName, string encodedPassword, CancellationToken cancellationToken = default)
    {
        var rows = await runner.QueryAsync<Row>(
            StoredProcedures.Auth.LicHoLogin,
            new { User = userName, Password = encodedPassword },
            cancellationToken);

        var row = rows.FirstOrDefault();
        if (row is null)
        {
            return null;
        }

        return new LicHoUserRecord(row.BODOCODE ?? string.Empty, row.GRPLOGIN ?? string.Empty);
    }
}
