using System.Data.Common;

namespace InsurerPortal.Infrastructure.Data;

public interface IDbConnectionFactory
{
    Task<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);
}
