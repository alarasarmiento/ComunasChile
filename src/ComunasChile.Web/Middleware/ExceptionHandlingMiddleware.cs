using ComunasChile.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Net.Sockets;

namespace ComunasChile.Web.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (ApiUnauthorizedException ex)
        {
            _logger.LogWarning(ex, "API respondio 401. Redirigiendo a Login. Path={Path}", ctx.Request.Path);
            await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            if (!ctx.Response.HasStarted)
            {
                var returnUrl = Uri.EscapeDataString(ctx.Request.Path + ctx.Request.QueryString);
                ctx.Response.Redirect($"/Account/Login?returnUrl={returnUrl}");
            }
        }
        catch (HttpRequestException ex) when (IsConnectionRefused(ex))
        {
            _logger.LogError(ex, "No se pudo contactar el API. Path={Path}", ctx.Request.Path);
            if (!ctx.Response.HasStarted)
            {
                ctx.Response.Redirect("/Home/Error?reason=api_offline");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepcion no controlada en Web. TraceId={TraceId}", ctx.TraceIdentifier);
            if (!ctx.Response.HasStarted)
            {
                ctx.Response.Redirect("/Home/Error");
            }
        }
    }

    private static bool IsConnectionRefused(HttpRequestException ex)
    {
        // Windows: WSAECONNREFUSED (10061) o el inner SocketException.
        for (Exception? e = ex; e is not null; e = e.InnerException)
        {
            if (e is SocketException se &&
                (se.SocketErrorCode == SocketError.ConnectionRefused ||
                 se.SocketErrorCode == SocketError.HostUnreachable ||
                 se.SocketErrorCode == SocketError.HostNotFound ||
                 se.SocketErrorCode == SocketError.TimedOut))
                return true;
        }
        return false;
    }
}
