using Microsoft.AspNetCore.Mvc;
using Nuvia.Web.Filters;
using Nuvia.Web.Models;
using Nuvia.Web.Services;

namespace Nuvia.Web.Controllers;

[RequiereSesion]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CatalogoController : Controller
{
    private readonly NuviaApiClient _api;

    public CatalogoController(NuviaApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? nombre)
    {
        var busqueda = nombre?.Trim();
        if (busqueda is { Length: > 100 })
        {
            TempData["Error"] = "La búsqueda admite hasta 100 caracteres.";
            busqueda = busqueda[..100];
        }

        var alimentos = await _api.ObtenerAlimentosAsync(string.IsNullOrEmpty(busqueda) ? null : busqueda);
        var redirigir = SesionNuvia.SiNoAutorizado(this, alimentos);
        if (redirigir is not null)
        {
            return redirigir;
        }

        if (!alimentos.Ok)
        {
            TempData["Error"] = alimentos.Error ?? "No se pudo cargar el catálogo.";
        }

        return View(new CatalogoPagina
        {
            Nombre = string.IsNullOrEmpty(busqueda) ? null : busqueda,
            Busqueda = !string.IsNullOrEmpty(busqueda),
            Alimentos = alimentos.Data ?? []
        });
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        if (id < 1)
        {
            return RedirectToAction(nameof(Index));
        }

        var alimentoTask = _api.ObtenerAlimentoAsync(id);
        var ofertasTask = _api.ObtenerOfertasAsync(id);
        await Task.WhenAll(alimentoTask, ofertasTask);

        var alimento = await alimentoTask;
        var redirigir = SesionNuvia.SiNoAutorizado(this, alimento);
        if (redirigir is not null)
        {
            return redirigir;
        }

        if (!alimento.Ok || alimento.Data is null)
        {
            TempData["Error"] = alimento.Error ?? "El alimento no existe.";
            return RedirectToAction(nameof(Index));
        }

        var ofertas = await ofertasTask;
        redirigir = SesionNuvia.SiNoAutorizado(this, ofertas);
        if (redirigir is not null)
        {
            return redirigir;
        }

        return View(new DetalleAlimentoPagina
        {
            Alimento = alimento.Data,
            Ofertas = ofertas.Data ?? [],
            ErrorOfertas = ofertas.Ok ? null : ofertas.Error
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Comprar(int idAlimento, int idUsuario)
    {
        var compra = await _api.AgregarCompraAsync(idAlimento, idUsuario);
        var redirigir = SesionNuvia.SiNoAutorizado(this, compra);
        if (redirigir is not null)
        {
            return redirigir;
        }

        if (!compra.Ok || compra.Data is null)
        {
            TempData["Error"] = compra.Error ?? "No se pudo añadir la compra.";
            return RedirectToAction(nameof(Detalle), new { id = idAlimento });
        }

        TempData["Ok"] = $"{compra.Data.NombreAlimento} se añadió a tu lista de compras.";
        return RedirectToAction("Index", "Compras");
    }
}
