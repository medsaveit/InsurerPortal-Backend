using InsurerPortal.Application.Interfaces.Auth;

namespace InsurerPortal.Tests.Support.MpPower;

public sealed class FakeMpPowerRegistrationRepository : IMpPowerRegistrationRepository
{
    public Task<bool> IsRegisteredAsync(string loginId, CancellationToken cancellationToken = default) =>
        Task.FromResult(string.Equals(loginId, FakeMpPowerLoginRepository.RegisteredUser, StringComparison.OrdinalIgnoreCase));
}
