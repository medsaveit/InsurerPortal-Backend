using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Interfaces.Auth;

public interface ILicHoLoginRepository
{
    Task<LicHoUserRecord?> FindUserAsync(string userName, string encodedPassword, CancellationToken cancellationToken = default);
}
