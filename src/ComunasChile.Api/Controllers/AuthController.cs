using ComunasChile.Api.Models;
using ComunasChile.Api.Services;
using ComunasChile.DataAccess.Repositories.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ComunasChile.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
[Consumes("application/json")]
public sealed class AuthController : ControllerBase
{
    private readonly IUsuarioRepository _usuarioRepo;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;
    private readonly IValidator<LoginRequest> _validator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IUsuarioRepository usuarioRepo,
        IPasswordHasher hasher,
        IJwtTokenService jwt,
        IValidator<LoginRequest> validator,
        ILogger<AuthController> logger)
    {
        _usuarioRepo = usuarioRepo;
        _hasher = hasher;
        _jwt = jwt;
        _validator = validator;
        _logger = logger;
    }

    /// <summary>Autentica un usuario y devuelve un token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var v = await _validator.ValidateAsync(request, ct);
        if (!v.IsValid) return ValidationProblem(v);

        var usuario = await _usuarioRepo.ObtenerPorCredencialAsync(request.Usuario, ct);
        if (usuario is null || !_hasher.Verify(request.Password, usuario.PasswordHash))
        {
            _logger.LogWarning("Intento de login fallido para usuario {Usuario}", request.Usuario);
            return Unauthorized(new ProblemResponse
            {
                Titulo = "Credenciales invalidas",
                Estado = StatusCodes.Status401Unauthorized,
                Detalle = "Usuario o contrasena incorrectos.",
                TraceId = HttpContext.TraceIdentifier
            });
        }

        await _usuarioRepo.ActualizarUltimoLoginAsync(usuario.IdUsuario, ct);

        var (token, expira) = _jwt.GenerarToken(usuario);
        _logger.LogInformation("Login exitoso {Usuario}", usuario.NombreUsuario);

        return Ok(new LoginResponse
        {
            Token = token,
            Expira = expira,
            NombreCompleto = usuario.NombreCompleto,
            Rol = usuario.Rol
        });
    }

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
