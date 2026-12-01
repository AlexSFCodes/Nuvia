using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuviaApi.Modules.Hogares.DTOs;
using NuviaApi.Modules.Hogares.Services;

namespace NuviaApi.Modules.Hogares.Controllers;

[ApiController]
[Authorize]
[Route("api/cuenta-hogar")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class HogarController : ControllerBase
{
    private readonly HogarService _hogarService;

    public HogarController(HogarService hogarService)
    {
        _hogarService = hogarService;
    }

    [HttpGet]
    public async Task<IActionResult> Obtener(CancellationToken cancellationToken)
    {
        if (!TryGetIdUsuario(out var idUsuario))
        {
            return Unauthorized();
        }

        var cuenta = await _hogarService.ObtenerAsync(idUsuario, cancellationToken);
        return cuenta is null
            ? NotFound(new { mensaje = "El usuario no existe." })
            : Ok(cuenta);
    }

    [HttpPost]
    public async Task<IActionResult> Guardar(HogarDto datos, CancellationToken cancellationToken)
    {
        if (!TryGetIdUsuario(out var idUsuario))
        {
            return Unauthorized();
        }

        var (cuenta, creado) = await _hogarService.GuardarAsync(idUsuario, datos, cancellationToken);
        if (cuenta is null)
        {
            return NotFound(new { mensaje = "El usuario no existe." });
        }

        return creado ? CreatedAtAction(nameof(Obtener), cuenta) : Ok(cuenta);
    }

    private bool TryGetIdUsuario(out int idUsuario)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), NumberStyles.None,
            CultureInfo.InvariantCulture, out idUsuario) && idUsuario > 0;
    }
}
