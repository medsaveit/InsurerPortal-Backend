using InsurerPortal.Application.Interfaces;
using InsurerPortal.Application.Interfaces.Auth;

namespace InsurerPortal.Tests.Support;

public sealed class FixedDateTimeProvider(DateTime utcNow) : IDateTimeProvider
{
    public DateTime UtcNow { get; } = utcNow;
}
