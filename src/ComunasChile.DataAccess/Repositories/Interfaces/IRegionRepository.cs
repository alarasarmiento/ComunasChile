using ComunasChile.DataAccess.Entities;

namespace ComunasChile.DataAccess.Repositories.Interfaces;

public interface IRegionRepository
{
    Task<IReadOnlyList<Region>> ListarAsync(CancellationToken cancellationToken = default);
    Task<Region?> ObtenerAsync(int idRegion, CancellationToken cancellationToken = default);
    Task<int> GuardarAsync(Region region, CancellationToken cancellationToken = default);
    Task EliminarAsync(int idRegion, CancellationToken cancellationToken = default);
}
