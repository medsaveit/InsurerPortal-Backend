using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Interfaces.Auth;

public interface ILicCustomerLoginRepository
{
    Task<LicCustomerRecord?> FindAsync(string policyNumber, string dateOfBirth, CancellationToken cancellationToken = default);
}
