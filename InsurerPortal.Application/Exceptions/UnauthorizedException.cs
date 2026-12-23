namespace InsurerPortal.Application.Exceptions;

public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Invalid credentials.") : base(message)
    {
    }
}
