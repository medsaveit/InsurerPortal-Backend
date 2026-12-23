using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Infrastructure.Security.Auth;
using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Tests.Support.Auth;

public sealed class FakeLicHoLoginRepository : ILicHoLoginRepository
{
    public const string ValidUser = "ravi";
    public const string ValidPassword = "secret";

    private static readonly string ValidEncoded = new LegacyPasswordEncoder().Encode(ValidPassword);

    public Task<LicHoUserRecord?> FindUserAsync(string userName, string encodedPassword, CancellationToken cancellationToken = default)
    {
        var found = userName == ValidUser && encodedPassword == ValidEncoded
            ? new LicHoUserRecord("BO001", "INSHO")
            : null;

        return Task.FromResult(found);
    }
}
