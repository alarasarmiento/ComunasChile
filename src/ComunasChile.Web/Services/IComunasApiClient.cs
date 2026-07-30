using ComunasChile.Web.Models;

namespace ComunasChile.Web.Services;

public interface IComunasApiClient
{
    Task<LoginResult?> LoginAsync(string usuario, string password, CancellationToken ct = default);
    Task<IReadOnlyList<RegionVm>> ListarRegionesAsync(CancellationToken ct = default);
    Task<RegionVm?> ObtenerRegionAsync(int idRegion, CancellationToken ct = default);
    Task<IReadOnlyList<ComunaVm>> ListarComunasAsync(int idRegion, CancellationToken ct = default);
    Task<ComunaVm?> ObtenerComunaAsync(int idRegion, int idComuna, CancellationToken ct = default);
    Task<ComunaVm?> GuardarComunaAsync(int idRegion, ComunaVm comuna, CancellationToken ct = default);
}

public sealed record LoginResult(string Token, DateTime Expira, string NombreCompleto, string Rol);
