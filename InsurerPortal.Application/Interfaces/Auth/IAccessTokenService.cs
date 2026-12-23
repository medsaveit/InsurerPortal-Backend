using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Interfaces.Auth;

public interface IAccessTokenService
{
    AccessToken Create(AuthenticatedUser user);
}
