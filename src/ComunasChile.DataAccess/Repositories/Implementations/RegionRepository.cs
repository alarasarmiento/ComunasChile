using ComunasChile.DataAccess.Entities;
using ComunasChile.DataAccess.Helpers;
using ComunasChile.DataAccess.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;

namespace ComunasChile.DataAccess.Repositories.Implementations;

public sealed class RegionRepository : IRegionRepository
{
    private readonly ISqlConnectionFactory _factory;
    private readonly ILogger<RegionRepository> _logger;

    public RegionRepository(ISqlConnectionFactory factory, ILogger<RegionRepository> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Region>> ListarAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Ejecutando geo.sp_Region_Listar");
        var lista = new List<Region>();

        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("geo.sp_Region_Listar", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            lista.Add(Map(reader));

        return lista;
    }

    public async Task<Region?> ObtenerAsync(int idRegion, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Ejecutando geo.sp_Region_Obtener IdRegion={IdRegion}", idRegion);

        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("geo.sp_Region_Obtener", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };
        cmd.AddInputParameter("@IdRegion", SqlDbType.Int, idRegion);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    public async Task<int> GuardarAsync(Region region, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(region);
        _logger.LogDebug("Ejecutando geo.sp_Region_Guardar IdRegion={IdRegion}", region.IdRegion);

        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("geo.sp_Region_Guardar", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };
        cmd.AddInputParameter("@IdRegion", SqlDbType.Int, region.IdRegion == 0 ? null : region.IdRegion);
        cmd.AddInputParameter("@Region", SqlDbType.NVarChar, region.Nombre, 150);
        cmd.AddInputParameter("@Activo", SqlDbType.Bit, region.Activo);
        var outId = cmd.AddOutputParameter("@IdSalida", SqlDbType.Int);

        await cmd.ExecuteNonQueryAsync(cancellationToken);
        return outId.Value is int i ? i : Convert.ToInt32(outId.Value);
    }

    public async Task EliminarAsync(int idRegion, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Ejecutando geo.sp_Region_Eliminar IdRegion={IdRegion}", idRegion);

        await using var conn = await _factory.CreateOpenAsync(cancellationToken);
        await using var cmd = new SqlCommand("geo.sp_Region_Eliminar", conn)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _factory.CommandTimeoutSeconds
        };
        cmd.AddInputParameter("@IdRegion", SqlDbType.Int, idRegion);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static Region Map(SqlDataReader r) => new()
    {
        IdRegion        = r.GetInt32(r.GetOrdinal("IdRegion")),
        Nombre          = r.GetString(r.GetOrdinal("Region")),
        FechaCreacion   = r.GetDateTime(r.GetOrdinal("FechaCreacion")),
        FechaActualiza  = r.IsDBNull(r.GetOrdinal("FechaActualiza")) ? null : r.GetDateTime(r.GetOrdinal("FechaActualiza")),
        Activo          = r.GetBoolean(r.GetOrdinal("Activo")),
        CantidadComunas = r.GetInt32(r.GetOrdinal("CantidadComunas"))
    };
}
