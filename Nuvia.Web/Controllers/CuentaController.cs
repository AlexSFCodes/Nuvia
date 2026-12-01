using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Nuvia.Web.Filters;
using Nuvia.Web.Models;
using Nuvia.Web.Services;

namespace Nuvia.Web.Controllers;

[RequiereSesion]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CuentaController : Controller
{
    private readonly NuviaApiClient _api;

    public CuentaController(NuviaApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cuenta = await _api.ObtenerCuentaAsync();
        var redirigir = SesionNuvia.SiNoAutorizado(this, cuenta);
        if (redirigir is not null)
        {
            return redirigir;
        }

        if (!cuenta.Ok || cuenta.Data is null)
        {
            TempData["Error"] = cuenta.Error ?? "No se pudo cargar la cuenta.";
            return View(new CuentaHogar
            {
                NombreUsuario = HttpContext.Session.GetString(SesionNuvia.Nombre) ?? string.Empty,
                Email = string.Empty,
                Restricciones = []
            });
        }

        if (!string.IsNullOrWhiteSpace(cuenta.Data.NombreUsuario))
        {
            HttpContext.Session.SetString(SesionNuvia.Nombre, cuenta.Data.NombreUsuario);
        }

        return View(cuenta.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(HogarFormViewModel form)
    {
        if (!TryLeerHogar(form, out var presupuesto, out var restricciones, out var tamano, out var error))
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Index));
        }

        var guardado = await _api.GuardarHogarAsync(presupuesto, restricciones, tamano);
        var redirigir = SesionNuvia.SiNoAutorizado(this, guardado);
        if (redirigir is not null)
        {
            return redirigir;
        }

        TempData[guardado.Ok ? "Ok" : "Error"] = guardado.Ok
            ? "Hogar actualizado."
            : guardado.Error ?? "No se pudo guardar el hogar.";
        return RedirectToAction(nameof(Index));
    }

    private static bool TryLeerHogar(
        HogarFormViewModel form,
        out decimal presupuesto,
        out List<string> restricciones,
        out int tamano,
        out string error)
    {
        presupuesto = 0;
        tamano = form.TamanoHogar;
        restricciones = (form.RestriccionesTexto ?? string.Empty)
            .Split(['\n', '\r', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(restriccion => restriccion.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var texto = (form.Presupuesto ?? string.Empty).Trim().Replace(',', '.');
        if (!decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out presupuesto)
            || presupuesto < 0
            || presupuesto > 9999999999999999.99m
            || decimal.Round(presupuesto, 2) != presupuesto)
        {
            error = "El presupuesto semanal debe ser un número mayor o igual a 0, con máximo dos decimales.";
            return false;
        }

        if (tamano < 1)
        {
            error = "El tamaño del hogar debe ser al menos 1.";
            return false;
        }

        error = string.Empty;
        return true;
    }
}
