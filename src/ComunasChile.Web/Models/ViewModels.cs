using System.ComponentModel.DataAnnotations;

namespace ComunasChile.Web.Models;

public sealed class RegionVm
{
    public int IdRegion { get; set; }
    public string Region { get; set; } = string.Empty;
    public int CantidadComunas { get; set; }
    public bool Activo { get; set; } = true;
}

public sealed class InformacionAdicionalVm
{
    [Range(0, double.MaxValue, ErrorMessage = "La superficie debe ser >= 0")]
    [Display(Name = "Superficie (km²)")]
    public decimal? Superficie { get; set; }

    [Range(0, long.MaxValue, ErrorMessage = "La poblacion debe ser >= 0")]
    [Display(Name = "Poblacion")]
    public long? Poblacion { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "La densidad debe ser >= 0")]
    [Display(Name = "Densidad (hab/km²)")]
    public decimal? Densidad { get; set; }
}

public sealed class ComunaVm
{
    public int IdComuna { get; set; }
    public int IdRegion { get; set; }
    public string? Region { get; set; }

    [Required(ErrorMessage = "El nombre de la comuna es obligatorio")]
    [StringLength(150)]
    [Display(Name = "Comuna")]
    public string Comuna { get; set; } = string.Empty;

    public InformacionAdicionalVm InformacionAdicional { get; set; } = new();

    public bool Activo { get; set; } = true;
}

public sealed class LoginVm
{
    [Required(ErrorMessage = "Ingrese el usuario")]
    [Display(Name = "Usuario")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese la contrasena")]
    [DataType(DataType.Password)]
    [Display(Name = "Contrasena")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
    public string? Error { get; set; }
}
