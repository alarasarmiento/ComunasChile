using ComunasChile.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComunasChile.Web.Controllers;

[Authorize]
public sealed class RegionController : Controller
{
    private readonly IComunasApiClient _api;

    public RegionController(IComunasApiClient api) => _api = api;

    // GET: /Region
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var regiones = await _api.ListarRegionesAsync(ct);
        return View(regiones);
    }

    // GET: /Region/Detalle/5
    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var region = await _api.ObtenerRegionAsync(id, ct);
        if (region is null) return NotFound();

        var comunas = await _api.ListarComunasAsync(id, ct);
        ViewBag.Region = region;
        return View(comunas);
    }
}
