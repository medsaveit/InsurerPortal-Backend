namespace InsurerPortal.Application.Interfaces.Auth;

public interface IMpPowerRegistrationRepository
{
    Task<bool> IsRegisteredAsync(string loginId, CancellationToken cancellationToken = default);
}
