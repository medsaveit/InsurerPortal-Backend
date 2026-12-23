using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Interfaces.Auth;

public interface IPortalLoginRepository
{
    Task<PortalUserRecord?> FindUserAsync(string userName, string password, CancellationToken cancellationToken = default);
}
