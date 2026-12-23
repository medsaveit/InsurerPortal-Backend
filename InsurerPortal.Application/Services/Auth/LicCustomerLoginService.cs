using System.Globalization;
using InsurerPortal.Application.Exceptions;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Domain.Users;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Services.Auth;

public sealed class LicCustomerLoginService
{
    private const int MaxPolicyNumberLength = 30;
    private const string DateFormat = "ddMMyyyy";

    private readonly ILicCustomerLoginRepository _repository;
    private readonly IAccessTokenService _tokenService;

    public LicCustomerLoginService(ILicCustomerLoginRepository repository, IAccessTokenService tokenService)
    {
        _repository = repository;
        _tokenService = tokenService;
    }

    public async Task<LicCustomerLoginResult> LoginAsync(
        LicCustomerLoginCommand command,
        CancellationToken cancellationToken = default)
    {
        var policyNumber = command.PolicyNumber?.Trim() ?? string.Empty;
        var dateOfBirth = command.DateOfBirth?.Trim() ?? string.Empty;

        Validate(policyNumber, dateOfBirth);

        var record = await _repository.FindAsync(policyNumber, dateOfBirth, cancellationToken);
        if (record is null)
        {
            throw new UnauthorizedException("Invalid credentials.");
        }

        var user = new AuthenticatedUser(
            UserName: policyNumber,
            Portal: PortalType.Lic.ToString(),
            BodoCode: string.Empty,
            GroupLogin: string.Empty,
            PolicyNumber: policyNumber);

        return new LicCustomerLoginResult(user, _tokenService.Create(user), record.CoveredPersonName);
    }

    private static void Validate(string policyNumber, string dateOfBirth)
    {
        var errors = new Dictionary<string, string[]>();

        if (policyNumber.Length == 0) errors[nameof(LicCustomerLoginCommand.PolicyNumber)] = ["Policy No. is required."];
        else if (policyNumber.Length > MaxPolicyNumberLength) errors[nameof(LicCustomerLoginCommand.PolicyNumber)] = ["Policy No. is too long."];

        if (dateOfBirth.Length == 0)
        {
            errors[nameof(LicCustomerLoginCommand.DateOfBirth)] = ["Date of birth is required."];
        }
        else if (!DateTime.TryParseExact(dateOfBirth, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            errors[nameof(LicCustomerLoginCommand.DateOfBirth)] = ["Enter the date of birth as DDMMYYYY."];
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }
}
