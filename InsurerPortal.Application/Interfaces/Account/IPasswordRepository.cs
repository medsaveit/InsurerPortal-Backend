namespace InsurerPortal.Application.Interfaces.Account;

public interface IPasswordRepository
{
    Task<bool> ChangePasswordAsync(string loginId, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
}
