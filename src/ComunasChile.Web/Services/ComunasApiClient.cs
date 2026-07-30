using ComunasChile.Web.Models;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ComunasChile.Web.Services;

/// <summary>
/// Cliente tipado que consume el API REST usando <see cref="HttpClient"/>.
/// El HttpClient se registra via AddHttpClient (patron Typed Client) para
/// aprovechar el HttpClientFactory. El token JWT se lee de la sesion en CADA
/// peticion y se adjunta a un <see cref="HttpRequestMessage"/> especifico
/// (evita mutaciones sobre DefaultRequestHeaders, que no son thread-safe).
/// </summary>
public sealed class ComunasApiClient : IComunasApiClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _httpContext;
    private readonly ILogger<ComunasApiClient> _logger;

    public ComunasApiClient(HttpClient http, IHttpContextAccessor httpContext, ILogger<ComunasApiClient> logger)
    {
        _http = http;
        _httpContext = httpContext;
        _logger = logger;
    }

    // -------------------------------------------------------------------
    // Helpers de peticion
    // -------------------------------------------------------------------
    private string? GetToken()
    {
        var ctx = _httpContext.HttpContext;
        if (ctx?.User?.Identity?.IsAuthenticated != true) return null;
        return ctx.User.FindFirst("JwtToken")?.Value;
    }

    private HttpRequestMessage BuildRequest(HttpMethod method, string relativeUrl, HttpContent? content = null, bool requiresAuth = true)
    {
        var req = new HttpRequestMessage(method, relativeUrl);
        if (content is not null) req.Content = content;

        if (requiresAuth)
        {
            var token = GetToken();
            if (!string.IsNullOrWhiteSpace(token))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _logger.LogWarning("Peticion {Method} {Url} sin token. El API respondera 401 y se redirigira a Login.", method, relativeUrl);
            }
        }

        return req;
    }

    private static async Task EnsureSuccessOrThrowAsync(HttpResponseMessage resp, CancellationToken ct)
    {
        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            var wwwAuth = string.Join(" | ", resp.Headers.WwwAuthenticate.Select(h => $"{h.Scheme} {h.Parameter}"));
            throw new ApiUnauthorizedException(
                string.IsNullOrWhiteSpace(wwwAuth)
                    ? "El API rechazo el token (401)."
                    : $"El API rechazo el token (401). Detalle: {wwwAuth}");
        }

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException(
                $"Peticion al API fallo con {(int)resp.StatusCode} {resp.ReasonPhrase}. Cuerpo: {body}",
                null, resp.StatusCode);
        }
    }

    // -------------------------------------------------------------------
    // Login (no requiere token)
    // -------------------------------------------------------------------
    public async Task<LoginResult?> LoginAsync(string usuario, string password, CancellationToken ct = default)
    {
        using var req = BuildRequest(HttpMethod.Post, "api/auth/login",
            JsonContent.Create(new { usuario, password }, options: JsonOpts),
            requiresAuth: false);

        using var resp = await _http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            _logger.LogWarning("Login rechazado StatusCode={StatusCode}", resp.StatusCode);
            return null;
        }

        var payload = await resp.Content.ReadFromJsonAsync<LoginPayload>(JsonOpts, ct);
        return payload is null ? null : new LoginResult(payload.Token, payload.Expira, payload.NombreCompleto, payload.Rol);
    }

    // -------------------------------------------------------------------
    // Regiones y comunas (requieren token)
    // -------------------------------------------------------------------
    public async Task<IReadOnlyList<RegionVm>> ListarRegionesAsync(CancellationToken ct = default)
    {
        using var req = BuildRequest(HttpMethod.Get, "api/region");
        using var resp = await _http.SendAsync(req, ct);
        await EnsureSuccessOrThrowAsync(resp, ct);

        var res = await resp.Content.ReadFromJsonAsync<List<RegionApi>>(JsonOpts, ct);
        return res is null
            ? Array.Empty<RegionVm>()
            : res.Select(x => new RegionVm { IdRegion = x.IdRegion, Region = x.Region, CantidadComunas = x.CantidadComunas, Activo = x.Activo }).ToList();
    }

    public async Task<RegionVm?> ObtenerRegionAsync(int idRegion, CancellationToken ct = default)
    {
        using var req = BuildRequest(HttpMethod.Get, $"api/region/{idRegion}");
        using var resp = await _http.SendAsync(req, ct);
        if (resp.StatusCode == HttpStatusCode.NotFound) return null;
        await EnsureSuccessOrThrowAsync(resp, ct);

        var x = (await resp.Content.ReadFromJsonAsync<RegionApi>(JsonOpts, ct))!;
        return new RegionVm { IdRegion = x.IdRegion, Region = x.Region, CantidadComunas = x.CantidadComunas, Activo = x.Activo };
    }

    public async Task<IReadOnlyList<ComunaVm>> ListarComunasAsync(int idRegion, CancellationToken ct = default)
    {
        using var req = BuildRequest(HttpMethod.Get, $"api/region/{idRegion}/comuna");
        using var resp = await _http.SendAsync(req, ct);
        await EnsureSuccessOrThrowAsync(resp, ct);

        var lista = await resp.Content.ReadFromJsonAsync<List<ComunaApi>>(JsonOpts, ct);
        return lista is null ? Array.Empty<ComunaVm>() : lista.Select(ToVm).ToList();
    }

    public async Task<ComunaVm?> ObtenerComunaAsync(int idRegion, int idComuna, CancellationToken ct = default)
    {
        using var req = BuildRequest(HttpMethod.Get, $"api/region/{idRegion}/comuna/{idComuna}");
        using var resp = await _http.SendAsync(req, ct);
        if (resp.StatusCode == HttpStatusCode.NotFound) return null;
        await EnsureSuccessOrThrowAsync(resp, ct);

        var x = (await resp.Content.ReadFromJsonAsync<ComunaApi>(JsonOpts, ct))!;
        return ToVm(x);
    }

    public async Task<ComunaVm?> GuardarComunaAsync(int idRegion, ComunaVm comuna, CancellationToken ct = default)
    {
        var payload = new ComunaApi
        {
            IdComuna = comuna.IdComuna,
            IdRegion = idRegion,
            Comuna = comuna.Comuna,
            Activo = comuna.Activo,
            InformacionAdicional = new InformacionAdicionalApi
            {
                Superficie = comuna.InformacionAdicional.Superficie,
                Poblacion = comuna.InformacionAdicional.Poblacion,
                Densidad = comuna.InformacionAdicional.Densidad
            }
        };

        using var req = BuildRequest(HttpMethod.Post, $"api/region/{idRegion}/comuna",
            JsonContent.Create(payload, options: JsonOpts));
        using var resp = await _http.SendAsync(req, ct);
        await EnsureSuccessOrThrowAsync(resp, ct);

        var x = (await resp.Content.ReadFromJsonAsync<ComunaApi>(JsonOpts, ct))!;
        return ToVm(x);
    }

    // -------------------------------------------------------------------
    // Mapper
    // -------------------------------------------------------------------
    private static ComunaVm ToVm(ComunaApi x) => new()
    {
        IdComuna = x.IdComuna,
        IdRegion = x.IdRegion,
        Region = x.Region,
        Comuna = x.Comuna,
        Activo = x.Activo,
        InformacionAdicional = new InformacionAdicionalVm
        {
            Superficie = x.InformacionAdicional?.Superficie,
            Poblacion = x.InformacionAdicional?.Poblacion,
            Densidad = x.InformacionAdicional?.Densidad
        }
    };

    // -------------------------------------------------------------------
    // DTOs de transporte
    // -------------------------------------------------------------------
    private sealed class LoginPayload
    {
        [JsonPropertyName("token")]           public string Token { get; set; } = string.Empty;
        [JsonPropertyName("expira")]          public DateTime Expira { get; set; }
        [JsonPropertyName("nombreCompleto")]  public string NombreCompleto { get; set; } = string.Empty;
        [JsonPropertyName("rol")]             public string Rol { get; set; } = string.Empty;
    }

    private sealed class RegionApi
    {
        [JsonPropertyName("idRegion")]        public int IdRegion { get; set; }
        [JsonPropertyName("region")]          public string Region { get; set; } = string.Empty;
        [JsonPropertyName("cantidadComunas")] public int CantidadComunas { get; set; }
        [JsonPropertyName("activo")]          public bool Activo { get; set; }
    }

    private sealed class ComunaApi
    {
        [JsonPropertyName("idComuna")]             public int IdComuna { get; set; }
        [JsonPropertyName("idRegion")]             public int IdRegion { get; set; }
        [JsonPropertyName("region")]               public string? Region { get; set; }
        [JsonPropertyName("comuna")]               public string Comuna { get; set; } = string.Empty;
        [JsonPropertyName("informacionAdicional")] public InformacionAdicionalApi? InformacionAdicional { get; set; }
        [JsonPropertyName("activo")]               public bool Activo { get; set; } = true;
    }

    private sealed class InformacionAdicionalApi
    {
        [JsonPropertyName("superficie")] public decimal? Superficie { get; set; }
        [JsonPropertyName("poblacion")]  public long? Poblacion { get; set; }
        [JsonPropertyName("densidad")]   public decimal? Densidad { get; set; }
    }
}
