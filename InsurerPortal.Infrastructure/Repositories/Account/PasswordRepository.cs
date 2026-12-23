using InsurerPortal.Application.Interfaces.Account;
using InsurerPortal.Infrastructure.Common;
using InsurerPortal.Infrastructure.Data;

namespace InsurerPortal.Infrastructure.Repositories.Account;

public sealed class PasswordRepository(IStoredProcedureRunner runner) : IPasswordRepository
{
    public async Task<bool> ChangePasswordAsync(string loginId, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        var rowsChanged = await runner.ExecuteAsync(
            StoredProcedures.Account.ChangePassword,
            new { OldPass = currentPassword, NPass = newPassword, Fcby = loginId },
            cancellationToken);

        return rowsChanged > 0;
    }
}
