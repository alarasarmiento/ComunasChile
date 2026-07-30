namespace ComunasChile.DataAccess.Entities;

public sealed class Comuna
{
    public int IdComuna { get; set; }
    public int IdRegion { get; set; }
    public string? Region { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public InformacionAdicional? InformacionAdicional { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualiza { get; set; }
    public bool Activo { get; set; } = true;
}

public sealed class InformacionAdicional
{
    public decimal? Superficie { get; set; }
    public long? Poblacion { get; set; }
    public decimal? Densidad { get; set; }
}
