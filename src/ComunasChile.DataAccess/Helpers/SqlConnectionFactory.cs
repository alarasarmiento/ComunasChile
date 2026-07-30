using ComunasChile.DataAccess.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace ComunasChile.DataAccess.Helpers;

/// <summary>
/// Fabrica de conexiones SQL. Registrada como Singleton en el contenedor de DI.
/// Cada llamada entrega una nueva SqlConnection (no se comparte la conexion abierta)
/// para permitir seguridad de threads y correcta gestion del pool de ADO.NET.
/// </summary>
public sealed class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly DataAccessOptions _options;

    public SqlConnectionFactory(IOptions<DataAccessOptions> options)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));

        if (string.IsNullOrWhiteSpace(_options.ConnectionString))
            throw new InvalidOperationException("La cadena de conexion 'DataAccess:ConnectionString' no esta configurada.");
    }

    public int CommandTimeoutSeconds => _options.CommandTimeoutSeconds;

    public SqlConnection Create() => new(_options.ConnectionString);

    public async Task<SqlConnection> CreateOpenAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        return connection;
    }
}
