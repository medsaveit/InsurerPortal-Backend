using InsurerPortal.Application.Interfaces;

namespace InsurerPortal.Tests.Support.MpPower;

public sealed class MutableClock(DateTime start) : IDateTimeProvider
{
    public DateTime UtcNow { get; set; } = start;
}
