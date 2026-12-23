using InsurerPortal.Application.Interfaces;
using InsurerPortal.Domain.Users;

namespace InsurerPortal.Tests.Support.Account;

public sealed class FakeCurrentUser : ICurrentUser
{
    public bool IsAuthenticated { get; init; } = true;
    public string LoginId { get; init; } = "INS01";
    public UserGroup Group { get; init; } = UserGroup.HeadOffice;
    public string Level { get; init; } = "1";
    public string InsuranceCompany { get; init; } = "NIA";
    public PortalType? Portal { get; init; } = PortalType.Insurer;
}
