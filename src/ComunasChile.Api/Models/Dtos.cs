namespace ComunasChile.Api.Models;

public sealed class RegionDto
{
    public int IdRegion { get; set; }
    public string Region { get; set; } = string.Empty;
    public int CantidadComunas { get; set; }
    public bool Activo { get; set; } = true;
}

public sealed class InformacionAdicionalDto
{
    public decimal? Superficie { get; set; }
    public long? Poblacion { get; set; }
    public decimal? Densidad { get; set; }
}

public sealed class ComunaDto
{
    public int IdComuna { get; set; }
    public int IdRegion { get; set; }
    public string? Region { get; set; }
    public string Comuna { get; set; } = string.Empty;
    public InformacionAdicionalDto? InformacionAdicional { get; set; }
    public bool Activo { get; set; } = true;
}

public sealed class LoginRequest
{
    public string Usuario { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public sealed class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime Expira { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}

public sealed class ProblemResponse
{
    public string Titulo { get; set; } = string.Empty;
    public int Estado { get; set; }
    public string? Detalle { get; set; }
    public string TraceId { get; set; } = string.Empty;
    public IReadOnlyDictionary<string, string[]>? Errores { get; set; }
}
