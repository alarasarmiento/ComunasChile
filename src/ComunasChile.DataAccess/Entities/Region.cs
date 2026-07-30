namespace ComunasChile.DataAccess.Entities;

public sealed class Region
{
    public int IdRegion { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualiza { get; set; }
    public bool Activo { get; set; } = true;
    public int CantidadComunas { get; set; }
}
