using ComunasChile.Web.Models;
using ComunasChile.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComunasChile.Web.Controllers;

[Authorize]
[Route("Comuna")]
public sealed class ComunaController : Controller
{
    private readonly IComunasApiClient _api;
    private readonly ILogger<ComunaController> _logger;

    public ComunaController(IComunasApiClient api, ILogger<ComunaController> logger)
    {
        _api = api;
        _logger = logger;
    }

    // GET: /Comuna/Editar/{idRegion}/{idComuna}
    [HttpGet("Editar/{idRegion:int}/{idComuna:int}")]
    public async Task<IActionResult> Editar(int idRegion, int idComuna, CancellationToken ct)
    {
        var comuna = await _api.ObtenerComunaAsync(idRegion, idComuna, ct);
        if (comuna is null) return NotFound();
        return View(comuna);
    }

    [HttpPost("Editar/{idRegion:int}/{idComuna:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int idRegion, int idComuna, ComunaVm vm, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(vm);

        vm.IdRegion = idRegion;
        vm.IdComuna = idComuna;

        try
        {
            var actualizada = await _api.GuardarComunaAsync(idRegion, vm, ct);
            _logger.LogInformation("Comuna actualizada Id={IdComuna}", actualizada?.IdComuna);
            TempData["Mensaje"] = $"La comuna \"{vm.Comuna}\" fue actualizada correctamente.";
            return RedirectToAction("Detalle", "Region", new { id = idRegion });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error al guardar comuna");
            ModelState.AddModelError(string.Empty, "No se pudo guardar. Verifique los datos e intente nuevamente.");
            return View(vm);
        }
    }
}
