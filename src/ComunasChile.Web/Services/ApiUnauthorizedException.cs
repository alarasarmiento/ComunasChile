namespace ComunasChile.Web.Services;

/// <summary>
/// Se lanza cuando el API REST responde 401. La captura hace que el usuario
/// sea redirigido a la pagina de login (via ExceptionHandlingMiddleware).
/// </summary>
public sealed class ApiUnauthorizedException : Exception
{
    public ApiUnauthorizedException(string message) : base(message) { }
}
