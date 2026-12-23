using InsurerPortal.Application.Models.Auth;

namespace InsurerPortal.Application.Services.Auth;


public sealed class LogoutService
{
    public Task ExecuteAsync(LogoutCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        return Task.CompletedTask;
    }
}
