using ComunasChile.DataAccess.Entities;

namespace ComunasChile.Api.Services;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiraUtc) GenerarToken(Usuario usuario);
}
