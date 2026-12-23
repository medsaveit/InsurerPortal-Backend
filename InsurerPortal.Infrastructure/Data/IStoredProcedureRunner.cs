using Dapper;

namespace InsurerPortal.Infrastructure.Data;

public interface IStoredProcedureRunner
{
    Task<IReadOnlyList<T>> QueryAsync<T>(string procedure, object? parameters = null, CancellationToken cancellationToken = default);

    Task<T?> QuerySingleOrDefaultAsync<T>(string procedure, object? parameters = null, CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<string, object?>?> QueryFirstRowAsync(string procedure, object? parameters = null, CancellationToken cancellationToken = default);

    Task<int> ExecuteAsync(string procedure, object? parameters = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs a stored procedure that returns multiple result sets (e.g. usp_InsurerClaimStatus with Flag='1'),
    /// keeping the connection open while <paramref name="map"/> reads each result set in order.
    /// </summary>
    Task<TResult> QueryMultipleAsync<TResult>(
        string procedure,
        object? parameters,
        Func<SqlMapper.GridReader, Task<TResult>> map,
        CancellationToken cancellationToken = default);
}
