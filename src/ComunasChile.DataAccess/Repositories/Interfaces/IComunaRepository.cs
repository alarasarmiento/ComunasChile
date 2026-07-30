using ComunasChile.DataAccess.Entities;

namespace ComunasChile.DataAccess.Repositories.Interfaces;

public interface IComunaRepository
{
    Task<IReadOnlyList<Comuna>> ListarPorRegionAsync(int idRegion, CancellationToken cancellationToken = default);
    Task<Comuna?> ObtenerAsync(int idRegion, int idComuna, CancellationToken cancellationToken = default);
    Task<int> GuardarAsync(Comuna comuna, CancellationToken cancellationToken = default);
    Task EliminarAsync(int idComuna, CancellationToken cancellationToken = default);
}
