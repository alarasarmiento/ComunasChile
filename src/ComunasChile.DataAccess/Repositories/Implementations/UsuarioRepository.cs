using ComunasChile.DataAccess.Entities;
using ComunasChile.DataAccess.Helpers;
using ComunasChile.DataAccess.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;

namespace ComunasChile.DataAccess.Repositories.Implementations;

public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly ISqlConnectionFactory _factory;
    private readonly ILogger<UsuarioRepository> _logger;

    public UsuarioRepository(ISqlConnectionFactory factory, ILogger<UsuarioRepository> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task<Usuario?> ObtenerPorCredencialAsync(string nombreUsuario, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Ejecutando sec.sp_Usuario_ObtenerPorCredencial");

        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("sec.sp_Usuario_ObtenerPorCredencial", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };
        cmd.AddInputParameter("@NombreUsuario", SqlDbType.NVarChar, nombreUsuario, 80);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;

        return new Usuario
        {
            IdUsuario      = reader.GetInt32(reader.GetOrdinal("IdUsuario")),
            NombreUsuario  = reader.GetString(reader.GetOrdinal("NombreUsuario")),
            NombreCompleto = reader.GetString(reader.GetOrdinal("NombreCompleto")),
            Email          = reader.GetString(reader.GetOrdinal("Email")),
            PasswordHash   = reader.GetString(reader.GetOrdinal("PasswordHash")),
            Rol            = reader.GetString(reader.GetOrdinal("Rol")),
            Activo         = reader.GetBoolean(reader.GetOrdinal("Activo")),
            FechaCreacion  = reader.GetDateTime(reader.GetOrdinal("FechaCreacion")),
            UltimoLogin    = reader.IsDBNull(reader.GetOrdinal("UltimoLogin")) ? null : reader.GetDateTime(reader.GetOrdinal("UltimoLogin"))
        };
    }

    public async Task ActualizarUltimoLoginAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("sec.sp_Usuario_ActualizarUltimoLogin", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };
        cmd.AddInputParameter("@IdUsuario", SqlDbType.Int, idUsuario);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<int> GuardarAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("sec.sp_Usuario_Guardar", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };
        cmd.AddInputParameter("@IdUsuario", SqlDbType.Int, usuario.IdUsuario == 0 ? null : usuario.IdUsuario);
        cmd.AddInputParameter("@NombreUsuario", SqlDbType.NVarChar, usuario.NombreUsuario, 80);
        cmd.AddInputParameter("@NombreCompleto", SqlDbType.NVarChar, usuario.NombreCompleto, 150);
        cmd.AddInputParameter("@Email", SqlDbType.NVarChar, usuario.Email, 150);
        cmd.AddInputParameter("@PasswordHash", SqlDbType.NVarChar, usuario.PasswordHash, 500);
        cmd.AddInputParameter("@Rol", SqlDbType.NVarChar, usuario.Rol, 30);
        cmd.AddInputParameter("@Activo", SqlDbType.Bit, usuario.Activo);
        var outId = cmd.AddOutputParameter("@IdSalida", SqlDbType.Int);

        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return outId.Value is int i ? i : Convert.ToInt32(outId.Value);
    }
}
