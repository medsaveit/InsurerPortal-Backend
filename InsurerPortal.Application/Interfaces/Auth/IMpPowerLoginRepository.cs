using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Interfaces.Auth;

public interface IMpPowerLoginRepository
{
    Task<PortalUserRecord?> FindUserAsync(string userName, string password, string companyCode, CancellationToken cancellationToken = default);
}
