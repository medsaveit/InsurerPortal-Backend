using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Account;
using InsurerPortal.Domain.Users;
using InsurerPortal.Application.Models.Account;

namespace InsurerPortal.Application.Services.Account;

public sealed class ChangePasswordService
{
    private const int MaxPasswordLength = 16;

    private readonly ICurrentUser _currentUser;
    private readonly IPasswordRepository _repository;

    public ChangePasswordService(ICurrentUser currentUser, IPasswordRepository repository)
    {
        _currentUser = currentUser;
        _repository = repository;
    }

    public async Task ChangeAsync(ChangePasswordCommand command, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthorizedException("Sign in to change your password.");
        }

        if (_currentUser.Portal is not (PortalType.Insurer or PortalType.Agent))
        {
            throw new ForbiddenException("Password change is not available for this account.");
        }

        var currentPassword = command.CurrentPassword?.Trim() ?? string.Empty;
        var newPassword = command.NewPassword?.Trim() ?? string.Empty;
        var confirmPassword = command.ConfirmPassword?.Trim() ?? string.Empty;

        Validate(currentPassword, newPassword, confirmPassword);

        var changed = await _repository.ChangePasswordAsync(_currentUser.LoginId, currentPassword, newPassword, cancellationToken);
        if (!changed)
        {
            throw new ValidationException(nameof(ChangePasswordCommand.CurrentPassword), "Current password is incorrect.");
        }
    }

    private static void Validate(string currentPassword, string newPassword, string confirmPassword)
    {
        var errors = new Dictionary<string, string[]>();

        if (currentPassword.Length == 0) errors[nameof(ChangePasswordCommand.CurrentPassword)] = ["Current password is required."];

        if (newPassword.Length == 0) errors[nameof(ChangePasswordCommand.NewPassword)] = ["New password is required."];
        else if (newPassword.Length > MaxPasswordLength) errors[nameof(ChangePasswordCommand.NewPassword)] = [$"New password can have at most {MaxPasswordLength} characters."];

        if (confirmPassword.Length == 0) errors[nameof(ChangePasswordCommand.ConfirmPassword)] = ["Confirm password is required."];
        else if (confirmPassword != newPassword) errors[nameof(ChangePasswordCommand.ConfirmPassword)] = ["Confirm password does not match the new password."];

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }
}
