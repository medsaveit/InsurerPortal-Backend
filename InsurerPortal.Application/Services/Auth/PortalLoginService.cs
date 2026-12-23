using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Domain.Users;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Services.Auth;

public sealed class PortalLoginService
{
    private const int MaxUserNameLength = 40;
    private const int MaxPasswordLength = 16;

    private readonly IPortalLoginRepository _repository;
    private readonly IAccessTokenService _tokenService;

    public PortalLoginService(IPortalLoginRepository repository, IAccessTokenService tokenService)
    {
        _repository = repository;
        _tokenService = tokenService;
    }

    public async Task<PortalLoginResult> LoginAsync(
        PortalType portal,
        PortalLoginCommand command,
        CancellationToken cancellationToken = default)
    {
        var userName = command.UserName?.Trim() ?? string.Empty;
        var password = command.Password?.Trim() ?? string.Empty;

        ValidateInput(userName, password);

        var record = await _repository.FindUserAsync(userName, password, cancellationToken);
        if (record is null)
        {
            throw new UnauthorizedException("Invalid User ID or password.");
        }

        if (!record.IsAuthorised)
        {
            throw new ForbiddenException("Your account is not authorised. Please contact the administrator.");
        }

        if (!PortalAccess.IsGroupAllowed(portal, record.Group))
        {
            throw new ForbiddenException("Unauthorized access. Please contact the administrator.");
        }

        var user = new AuthenticatedUser(
            record.LoginId,
            portal.ToString(),
            BodoCode: string.Empty,
            GroupLogin: record.Group,
            Level: record.Level,
            InsuranceCompany: record.InsuranceCompany,
            Branch: record.Branch);

        return new PortalLoginResult(user, _tokenService.Create(user), record.PasswordChangeRequired);
    }

    private static void ValidateInput(string userName, string password)
    {
        var errors = new Dictionary<string, string[]>();

        if (userName.Length == 0) errors[nameof(PortalLoginCommand.UserName)] = ["User ID is required."];
        else if (userName.Length > MaxUserNameLength) errors[nameof(PortalLoginCommand.UserName)] = ["Incorrect user id."];

        if (password.Length == 0) errors[nameof(PortalLoginCommand.Password)] = ["Password is required."];
        else if (password.Length > MaxPasswordLength) errors[nameof(PortalLoginCommand.Password)] = ["Incorrect password."];

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }
}
