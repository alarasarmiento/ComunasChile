using System.Diagnostics;

namespace ComunasChile.Api.Middleware;

public sealed class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await _next(ctx);
        }
        finally
        {
            sw.Stop();
            _logger.LogInformation(
                "HTTP {Method} {Path}{Query} -> {StatusCode} en {ElapsedMs} ms (TraceId={TraceId})",
                ctx.Request.Method,
                ctx.Request.Path,
                ctx.Request.QueryString,
                ctx.Response.StatusCode,
                sw.ElapsedMilliseconds,
                ctx.TraceIdentifier);
        }
    }
}
