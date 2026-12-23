using InsurerPortal.Domain.Users;

namespace InsurerPortal.Application.Interfaces;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    string LoginId { get; }

    UserGroup Group { get; }

    string Level { get; }

    string InsuranceCompany { get; }

    PortalType? Portal { get; }
}
