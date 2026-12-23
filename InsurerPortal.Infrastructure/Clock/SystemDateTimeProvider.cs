using InsurerPortal.Application.Interfaces;

namespace InsurerPortal.Infrastructure.Clock;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
