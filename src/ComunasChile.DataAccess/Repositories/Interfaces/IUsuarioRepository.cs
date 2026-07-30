using ComunasChile.DataAccess.Entities;

namespace ComunasChile.DataAccess.Repositories.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorCredencialAsync(string nombreUsuario, CancellationToken cancellationToken = default);
    Task ActualizarUltimoLoginAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task<int> GuardarAsync(Usuario usuario, CancellationToken cancellationToken = default);
}
