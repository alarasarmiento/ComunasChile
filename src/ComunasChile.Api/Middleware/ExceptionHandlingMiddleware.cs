using ComunasChile.Api.Models;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace ComunasChile.Api.Middleware;

/// <summary>
/// Middleware global de manejo de excepciones. Traduce excepciones en respuestas
/// homogeneas tipo ProblemDetails con trazabilidad.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        var traceId = context.TraceIdentifier;
        int status;
        string titulo;

        switch (ex)
        {
            case ArgumentException:
                status = StatusCodes.Status400BadRequest;
                titulo = "Solicitud invalida";
                break;
            case UnauthorizedAccessException:
                status = StatusCodes.Status401Unauthorized;
                titulo = "No autorizado";
                break;
            case KeyNotFoundException:
                status = StatusCodes.Status404NotFound;
                titulo = "Recurso no encontrado";
                break;
            case SqlException sql:
                status = StatusCodes.Status500InternalServerError;
                titulo = "Error de base de datos";
                _logger.LogError(sql, "Error SQL {Number}: {Message} TraceId={TraceId}", sql.Number, sql.Message, traceId);
                break;
            default:
                status = StatusCodes.Status500InternalServerError;
                titulo = "Error inesperado";
                break;
        }

        _logger.LogError(ex, "Excepcion no controlada. TraceId={TraceId}", traceId);

        var payload = new ProblemResponse
        {
            Titulo = titulo,
            Estado = status,
            Detalle = _env.IsDevelopment() ? ex.Message : "Ocurrio un error procesando la solicitud.",
            TraceId = traceId
        };

        context.Response.Clear();
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.StatusCode = status;
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, JsonOpts));
    }
}
