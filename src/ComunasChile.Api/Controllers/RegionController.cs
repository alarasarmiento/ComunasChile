using ComunasChile.Api.Models;
using ComunasChile.Api.Services;
using ComunasChile.DataAccess.Repositories.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComunasChile.Api.Controllers;

[ApiController]
[Route("api/region")]
[Authorize]
[Produces("application/json")]
[Consumes("application/json")]
public sealed class RegionController : ControllerBase
{
    private readonly IRegionRepository _regionRepo;
    private readonly IComunaRepository _comunaRepo;
    private readonly IValidator<ComunaDto> _comunaValidator;
    private readonly ILogger<RegionController> _logger;

    public RegionController(
        IRegionRepository regionRepo,
        IComunaRepository comunaRepo,
        IValidator<ComunaDto> comunaValidator,
        ILogger<RegionController> logger)
    {
        _regionRepo = regionRepo;
        _comunaRepo = comunaRepo;
        _comunaValidator = comunaValidator;
        _logger = logger;
    }

    /// <summary>Lista todas las regiones activas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RegionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken ct)
    {
        var regiones = await _regionRepo.ListarAsync(ct);
        return Ok(regiones.Select(r => r.ToDto()));
    }

    /// <summary>Obtiene la informacion de 1 region.</summary>
    [HttpGet("{idRegion:int:min(1)}")]
    [ProducesResponseType(typeof(RegionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(int idRegion, CancellationToken ct)
    {
        var region = await _regionRepo.ObtenerAsync(idRegion, ct);
        if (region is null) return NotFoundResponse($"Region {idRegion} no existe.");
        return Ok(region.ToDto());
    }

    /// <summary>Lista las comunas de la region indicada.</summary>
    [HttpGet("{idRegion:int:min(1)}/comuna")]
    [ProducesResponseType(typeof(IEnumerable<ComunaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListarComunas(int idRegion, CancellationToken ct)
    {
        var region = await _regionRepo.ObtenerAsync(idRegion, ct);
        if (region is null) return NotFoundResponse($"Region {idRegion} no existe.");

        var comunas = await _comunaRepo.ListarPorRegionAsync(idRegion, ct);
        return Ok(comunas.Select(c => c.ToDto()));
    }

    /// <summary>Obtiene la informacion de 1 comuna.</summary>
    [HttpGet("{idRegion:int:min(1)}/comuna/{idComuna:int:min(1)}")]
    [ProducesResponseType(typeof(ComunaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerComuna(int idRegion, int idComuna, CancellationToken ct)
    {
        var comuna = await _comunaRepo.ObtenerAsync(idRegion, idComuna, ct);
        if (comuna is null) return NotFoundResponse($"Comuna {idComuna} no existe en la region {idRegion}.");
        return Ok(comuna.ToDto());
    }

    /// <summary>Actualiza (o crea) la informacion de una comuna dentro de la region indicada.</summary>
    [HttpPost("{idRegion:int:min(1)}/comuna")]
    [ProducesResponseType(typeof(ComunaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GuardarComuna(int idRegion, [FromBody] ComunaDto dto, CancellationToken ct)
    {
        dto.IdRegion = idRegion;

        var v = await _comunaValidator.ValidateAsync(dto, ct);
        if (!v.IsValid) return ValidationProblem(v);

        var region = await _regionRepo.ObtenerAsync(idRegion, ct);
        if (region is null) return NotFoundResponse($"Region {idRegion} no existe.");

        var idGuardado = await _comunaRepo.GuardarAsync(dto.ToEntity(idRegion), ct);
        _logger.LogInformation("Comuna guardada Id={Id} IdRegion={IdRegion}", idGuardado, idRegion);

        var guardada = await _comunaRepo.ObtenerAsync(idRegion, idGuardado, ct);
        return Ok(guardada!.ToDto());
    }

    private IActionResult NotFoundResponse(string detalle) =>
        NotFound(new ProblemResponse
        {
            Titulo = "Recurso no encontrado",
            Estado = StatusCodes.Status404NotFound,
            Detalle = detalle,
            TraceId = HttpContext.TraceIdentifier
        });

    private IActionResult ValidationProblem(FluentValidation.Results.ValidationResult result)
    {
        var errors = result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray());

        return BadRequest(new ProblemResponse
        {
            Titulo = "Datos invalidos",
            Estado = StatusCodes.Status400BadRequest,
            TraceId = HttpContext.TraceIdentifier,
            Errores = errors
        });
    }
}
