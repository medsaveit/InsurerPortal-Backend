using InsurerPortal.Application.Interfaces.Auth;
using InsurerPortal.Infrastructure.Data;

namespace InsurerPortal.Infrastructure.Repositories.Auth;

public sealed class MpPowerRegistrationRepository(IDbConnectionFactory connectionFactory) : IMpPowerRegistrationRepository
{
    private const string IsRegisteredSql = "SELECT TOP (1) 1 FROM MIMSMP1005 WHERE username = @username";

    public async Task<bool> IsRegisteredAsync(string loginId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        using var command = connection.CreateCommand();
        command.CommandText = IsRegisteredSql;

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@username";
        parameter.Value = loginId;
        command.Parameters.Add(parameter);

        return await command.ExecuteScalarAsync(cancellationToken) is not null;
    }
}
