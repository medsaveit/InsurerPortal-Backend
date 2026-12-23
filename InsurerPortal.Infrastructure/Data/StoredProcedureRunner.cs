using System.Data;
using Dapper;
using Microsoft.Extensions.Options;

namespace InsurerPortal.Infrastructure.Data;

public sealed class StoredProcedureRunner : IStoredProcedureRunner
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly DatabaseOptions _options;

    public StoredProcedureRunner(IDbConnectionFactory connectionFactory, IOptions<DatabaseOptions> options)
    {
        _connectionFactory = connectionFactory;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<T>> QueryAsync<T>(string procedure, object? parameters = null, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<T>(CreateCommand(procedure, parameters, cancellationToken));
        return rows.AsList();
    }

    public async Task<T?> QuerySingleOrDefaultAsync<T>(string procedure, object? parameters = null, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<T>(CreateCommand(procedure, parameters, cancellationToken));
    }

    public async Task<IReadOnlyDictionary<string, object?>?> QueryFirstRowAsync(string procedure, object? parameters = null, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var reader = await connection.ExecuteReaderAsync(CreateCommand(procedure, parameters, cancellationToken));
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        for (var index = 0; index < reader.FieldCount; index++)
        {
            row.TryAdd(reader.GetName(index), reader.IsDBNull(index) ? null : reader.GetValue(index));
        }

        return row;
    }

    public async Task<int> ExecuteAsync(string procedure, object? parameters = null, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        return await connection.ExecuteAsync(CreateCommand(procedure, parameters, cancellationToken));
    }

    public async Task<TResult> QueryMultipleAsync<TResult>(
        string procedure,
        object? parameters,
        Func<SqlMapper.GridReader, Task<TResult>> map,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using var reader = await connection.QueryMultipleAsync(CreateCommand(procedure, parameters, cancellationToken));
        return await map(reader);
    }

    private CommandDefinition CreateCommand(string procedure, object? parameters, CancellationToken cancellationToken) =>
        new(procedure,
            parameters,
            commandType: CommandType.StoredProcedure,
            commandTimeout: _options.CommandTimeoutSeconds,
            cancellationToken: cancellationToken);
}
