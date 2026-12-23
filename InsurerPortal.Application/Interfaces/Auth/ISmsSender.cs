namespace InsurerPortal.Application.Interfaces.Auth;

public interface ISmsSender
{
    Task<bool> SendOtpAsync(string mobile, string code, CancellationToken cancellationToken = default);
}
