using ComunasChile.Api.Models;
using ComunasChile.DataAccess.Entities;

namespace ComunasChile.Api.Services;

internal static class Mappers
{
    public static RegionDto ToDto(this Region r) => new()
    {
        IdRegion        = r.IdRegion,
        Region          = r.Nombre,
        CantidadComunas = r.CantidadComunas,
        Activo          = r.Activo
    };

    public static ComunaDto ToDto(this Comuna c) => new()
    {
        IdComuna = c.IdComuna,
        IdRegion = c.IdRegion,
        Region   = c.Region,
        Comuna   = c.Nombre,
        Activo   = c.Activo,
        InformacionAdicional = c.InformacionAdicional is null ? null : new InformacionAdicionalDto
        {
            Superficie = c.InformacionAdicional.Superficie,
            Poblacion  = c.InformacionAdicional.Poblacion,
            Densidad   = c.InformacionAdicional.Densidad
        }
    };

    public static Comuna ToEntity(this ComunaDto d, int idRegionRuta) => new()
    {
        IdComuna = d.IdComuna,
        IdRegion = idRegionRuta,
        Nombre   = d.Comuna,
        Activo   = d.Activo,
        InformacionAdicional = d.InformacionAdicional is null ? null : new InformacionAdicional
        {
            Superficie = d.InformacionAdicional.Superficie,
            Poblacion  = d.InformacionAdicional.Poblacion,
            Densidad   = d.InformacionAdicional.Densidad
        }
    };
}
