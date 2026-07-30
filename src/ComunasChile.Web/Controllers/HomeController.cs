using Microsoft.AspNetCore.Mvc;

namespace ComunasChile.Web.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Region");

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(string? reason = null)
    {
        ViewBag.Reason = reason;
        return View();
    }
}
