using InsurerPortal.Application.Interfaces.Account;

namespace InsurerPortal.Tests.Support.Account;

public sealed class FakePasswordRepository : IPasswordRepository
{
    public const string CurrentPassword = "Old@123";

    public string? LastLoginId { get; private set; }
    public string? LastNewPassword { get; private set; }

    public Task<bool> ChangePasswordAsync(string loginId, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        if (currentPassword != CurrentPassword)
        {
            return Task.FromResult(false);
        }

        LastLoginId = loginId;
        LastNewPassword = newPassword;
        return Task.FromResult(true);
    }
}
