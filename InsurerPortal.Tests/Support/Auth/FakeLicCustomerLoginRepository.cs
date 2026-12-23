using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Support.Auth;

public sealed class FakeLicCustomerLoginRepository : ILicCustomerLoginRepository
{
    public const string PolicyNumber = "115092501";
    public const string DateOfBirth = "21121964";
    public const string CoveredPerson = "Ravi Kumar";

    public Task<LicCustomerRecord?> FindAsync(string policyNumber, string dateOfBirth, CancellationToken cancellationToken = default)
    {
        var found = policyNumber == PolicyNumber && dateOfBirth == DateOfBirth
            ? new LicCustomerRecord(CoveredPerson)
            : null;

        return Task.FromResult(found);
    }
}
