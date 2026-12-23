using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Domain.Users;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Services.Auth;

public sealed class LicHoLoginService
{
    private readonly ILicHoLoginRepository _repository;
    private readonly ILegacyPasswordEncoder _passwordEncoder;
    private readonly IAccessTokenService _tokenService;

    public LicHoLoginService(
        ILicHoLoginRepository repository,
        ILegacyPasswordEncoder passwordEncoder,
        IAccessTokenService tokenService)
    {
        _repository = repository;
        _passwordEncoder = passwordEncoder;
        _tokenService = tokenService;
    }

    public async Task<LicHoLoginResult> LoginAsync(LicHoLoginCommand command, CancellationToken cancellationToken = default)
    {
        var userName = command.UserName?.Trim() ?? string.Empty;
        var password = command.Password?.Trim() ?? string.Empty;

        var errors = new Dictionary<string, string[]>();
        if (userName.Length == 0) errors[nameof(LicHoLoginCommand.UserName)] = ["User ID is required."];
        if (password.Length == 0) errors[nameof(LicHoLoginCommand.Password)] = ["Password is required."];
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var record = await _repository.FindUserAsync(userName, _passwordEncoder.Encode(password), cancellationToken);
        if (record is null)
        {
            throw new UnauthorizedException("Invalid User ID or password.");
        }

        var user = new AuthenticatedUser(userName, PortalType.Lic.ToString(), record.BodoCode, record.GroupLogin);
        var token = _tokenService.Create(user);

        return new LicHoLoginResult(user, token);
    }
}
