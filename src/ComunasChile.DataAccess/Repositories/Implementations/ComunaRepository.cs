using ComunasChile.DataAccess.Entities;
using ComunasChile.DataAccess.Helpers;
using ComunasChile.DataAccess.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Text.Json;

namespace ComunasChile.DataAccess.Repositories.Implementations;

public sealed class ComunaRepository : IComunaRepository
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = null
    };

    private readonly ISqlConnectionFactory _factory;
    private readonly ILogger<ComunaRepository> _logger;

    public ComunaRepository(ISqlConnectionFactory factory, ILogger<ComunaRepository> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Comuna>> ListarPorRegionAsync(int idRegion, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Ejecutando geo.sp_Comuna_ListarPorRegion IdRegion={IdRegion}", idRegion);

        var lista = new List<Comuna>();

        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("geo.sp_Comuna_ListarPorRegion", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };
        cmd.AddInputParameter("@IdRegion", SqlDbType.Int, idRegion);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            lista.Add(Map(reader));

        return lista;
    }

    public async Task<Comuna?> ObtenerAsync(int idRegion, int idComuna, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Ejecutando geo.sp_Comuna_Obtener IdRegion={IdRegion} IdComuna={IdComuna}", idRegion, idComuna);

        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("geo.sp_Comuna_Obtener", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };
        cmd.AddInputParameter("@IdRegion", SqlDbType.Int, idRegion);
        cmd.AddInputParameter("@IdComuna", SqlDbType.Int, idComuna);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    public async Task<int> GuardarAsync(Comuna comuna, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(comuna);
        _logger.LogDebug("Ejecutando geo.sp_Comuna_Guardar IdComuna={IdComuna}", comuna.IdComuna);

        string? infoJson = comuna.InformacionAdicional is null
            ? null
            : JsonSerializer.Serialize(comuna.InformacionAdicional, JsonOpts);

        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("geo.sp_Comuna_Guardar", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };
        cmd.AddInputParameter("@IdComuna", SqlDbType.Int, comuna.IdComuna == 0 ? null : comuna.IdComuna);
        cmd.AddInputParameter("@IdRegion", SqlDbType.Int, comuna.IdRegion);
        cmd.AddInputParameter("@Comuna", SqlDbType.NVarChar, comuna.Nombre, 150);
        cmd.AddInputParameter("@InformacionAdicional", SqlDbType.NVarChar, (object?)infoJson, -1);
        cmd.AddInputParameter("@Activo", SqlDbType.Bit, comuna.Activo);
        var outId = cmd.AddOutputParameter("@IdSalida", SqlDbType.Int);

        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return outId.Value is int i ? i : Convert.ToInt32(outId.Value);
    }

    public async Task EliminarAsync(int idComuna, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Ejecutando geo.sp_Comuna_Eliminar IdComuna={IdComuna}", idComuna);

        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("geo.sp_Comuna_Eliminar", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };
        cmd.AddInputParameter("@IdComuna", SqlDbType.Int, idComuna);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static Comuna Map(SqlDataReader r)
    {
        var jsonOrdinal = r.GetOrdinal("InformacionAdicional");
        InformacionAdicional? info = null;

        if (!r.IsDBNull(jsonOrdinal))
        {
            var json = r.GetString(jsonOrdinal);
            if (!string.IsNullOrWhiteSpace(json))
            {
                try { info = JsonSerializer.Deserialize<InformacionAdicional>(json, JsonOpts); }
                catch (JsonException) { info = null; }
            }
        }

        return new Comuna
        {
            IdComuna             = r.GetInt32(r.GetOrdinal("IdComuna")),
            IdRegion             = r.GetInt32(r.GetOrdinal("IdRegion")),
            Region               = r.GetString(r.GetOrdinal("Region")),
            Nombre               = r.GetString(r.GetOrdinal("Comuna")),
            InformacionAdicional = info,
            FechaCreacion        = r.GetDateTime(r.GetOrdinal("FechaCreacion")),
            FechaActualiza       = r.IsDBNull(r.GetOrdinal("FechaActualiza")) ? null : r.GetDateTime(r.GetOrdinal("FechaActualiza")),
            Activo               = r.GetBoolean(r.GetOrdinal("Activo"))
        };
    }
}
