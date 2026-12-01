using Microsoft.AspNetCore.Mvc;
using Nuvia.Web.Filters;
using Nuvia.Web.Models;
using Nuvia.Web.Services;

namespace Nuvia.Web.Controllers;

[RequiereSesion]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class ComprasController : Controller
{
    private readonly NuviaApiClient _api;

    public ComprasController(NuviaApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var compras = await _api.ObtenerComprasAsync();
        var redirigir = SesionNuvia.SiNoAutorizado(this, compras);
        if (redirigir is not null)
        {
            return redirigir;
        }

        if (!compras.Ok)
        {
            TempData["Error"] = compras.Error ?? "No se pudo cargar la lista de compras.";
        }

        return View(compras.Data ?? []);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Actualizar(int idCompras)
    {
        var comprado = Request.Form["comprado"].Any(valor =>
            string.Equals(valor, "true", StringComparison.OrdinalIgnoreCase));

        var actualizada = await _api.ActualizarCompradoAsync(idCompras, comprado);
        var redirigir = SesionNuvia.SiNoAutorizado(this, actualizada);
        if (redirigir is not null)
        {
            return redirigir;
        }

        if (!actualizada.Ok)
        {
            TempData["Error"] = actualizada.Error ?? "No se pudo actualizar la compra.";
        }

        return RedirectToAction(nameof(Index));
    }
}
