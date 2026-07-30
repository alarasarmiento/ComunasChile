using Microsoft.Data.SqlClient;

namespace ComunasChile.DataAccess.Helpers;

public interface ISqlConnectionFactory
{
    SqlConnection Create();
    Task<SqlConnection> CreateOpenAsync(CancellationToken cancellationToken = default);
    int CommandTimeoutSeconds { get; }
}
