using Microsoft.AspNetCore.Mvc;
using Nuvia.Web.Models;
using Nuvia.Web.Services;

namespace Nuvia.Web.Controllers;

public class AuthController : Controller
{
    private readonly NuviaApiClient _api;

    public AuthController(NuviaApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (SesionNuvia.EstaActiva(HttpContext))
        {
            return RedirectToAction("Index", "Catalogo");
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var login = await _api.LoginAsync(model.Email, model.Password);
        if (!login.Ok || string.IsNullOrWhiteSpace(login.Data?.AccessToken))
        {
            ModelState.AddModelError(string.Empty, login.Error ?? "No se pudo iniciar sesión.");
            model.Password = string.Empty;
            return View(model);
        }

        SesionNuvia.Iniciar(HttpContext, login.Data.AccessToken, model.Email);
        var me = await _api.MeAsync();
        if (me.Ok && me.Data is not null && !string.IsNullOrWhiteSpace(me.Data.NombreUsuario))
        {
            SesionNuvia.Iniciar(HttpContext, login.Data.AccessToken, me.Data.NombreUsuario);
        }

        return RedirectToAction("Index", "Catalogo");
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (SesionNuvia.EstaActiva(HttpContext))
        {
            return RedirectToAction("Index", "Catalogo");
        }

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var registro = await _api.RegistrarAsync(model.NombreUsuario.Trim(), model.Email.Trim(), model.Password);
        if (!registro.Ok)
        {
            ModelState.AddModelError(string.Empty, registro.Error ?? "No se pudo crear la cuenta.");
            model.Password = string.Empty;
            return View(model);
        }

        TempData["Ok"] = "Cuenta creada. Ya puedes iniciar sesión.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Salir()
    {
        SesionNuvia.Cerrar(HttpContext);
        return RedirectToAction(nameof(Login));
    }
}
