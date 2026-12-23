namespace InsurerPortal.Application.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
