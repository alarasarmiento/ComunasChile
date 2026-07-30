using ComunasChile.Web.Models;
using ComunasChile.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ComunasChile.Web.Controllers;

public sealed class AccountController : Controller
{
    private readonly IComunasApiClient _api;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IComunasApiClient api, ILogger<AccountController> logger)
    {
        _api = api;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
        => View(new LoginVm { ReturnUrl = returnUrl });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(vm);

        // Las excepciones de conexion (API caido, timeout) las maneja
        // ExceptionHandlingMiddleware -> /Home/Error?reason=api_offline.
        var result = await _api.LoginAsync(vm.Usuario, vm.Password, ct);
        if (result is null)
        {
            vm.Error = "Usuario o contrasena incorrectos.";
            return View(vm);
        }

        // El JWT viaja como claim dentro del cookie de autenticacion.
        // Asi no depende de la sesion (memoria) para sobrevivir entre requests.
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, result.NombreCompleto),
            new Claim(ClaimTypes.Role, result.Rol),
            new Claim("Usuario", vm.Usuario),
            new Claim("JwtToken", result.Token),
            new Claim("JwtExpira", result.Expira.ToString("O"))
        }, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = result.Expira
            });

        _logger.LogInformation("Login exitoso para {Usuario}", vm.Usuario);

        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            return Redirect(vm.ReturnUrl);
        return RedirectToAction("Index", "Region");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccesoDenegado() => View();
}
