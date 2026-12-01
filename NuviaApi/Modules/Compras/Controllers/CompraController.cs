using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuviaApi.Modules.Compras.DTOs;
using NuviaApi.Modules.Compras.Services;

namespace NuviaApi.Modules.Compras.Controllers;

[ApiController]
[Authorize]
[Route("api/compras")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CompraController : ControllerBase
{
    private readonly CompraService _compraService;

    public CompraController(CompraService compraService)
    {
        _compraService = compraService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerLista(CancellationToken cancellationToken)
    {
        if (!TryGetIdUsuario(out var idUsuario))
        {
            return Unauthorized();
        }

        return Ok(await _compraService.ObtenerListaAsync(idUsuario, cancellationToken));
    }

    [HttpGet("{idCompras:int:min(1)}")]
    public async Task<IActionResult> ObtenerPorId(int idCompras, CancellationToken cancellationToken)
    {
        if (!TryGetIdUsuario(out var idUsuario))
        {
            return Unauthorized();
        }

        var compra = await _compraService.ObtenerPorIdAsync(idUsuario, idCompras, cancellationToken);
        return compra is null
            ? NotFound(new { mensaje = "La compra no existe en tu lista." })
            : Ok(compra);
    }

    [HttpPost]
    public async Task<IActionResult> Agregar(AgregarCompraDto datos, CancellationToken cancellationToken)
    {
        if (!TryGetIdUsuario(out var idUsuario))
        {
            return Unauthorized();
        }

        var compra = await _compraService.AgregarAsync(idUsuario, datos, cancellationToken);
        return compra is null
            ? NotFound(new { mensaje = "No se encontro el usuario o la oferta seleccionada." })
            : CreatedAtAction(nameof(ObtenerPorId), new { idCompras = compra.IdCompras }, compra);
    }

    [HttpPatch("{idCompras:int:min(1)}/comprado")]
    public async Task<IActionResult> ActualizarComprado(
        int idCompras, ActualizarCompradoDto datos, CancellationToken cancellationToken)
    {
        if (!TryGetIdUsuario(out var idUsuario))
        {
            return Unauthorized();
        }

        var compra = await _compraService.ActualizarCompradoAsync(
            idUsuario, idCompras, datos.Comprado, cancellationToken);
        return compra is null
            ? NotFound(new { mensaje = "La compra no existe en tu lista." })
            : Ok(compra);
    }

    private bool TryGetIdUsuario(out int idUsuario)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), NumberStyles.None,
            CultureInfo.InvariantCulture, out idUsuario) && idUsuario > 0;
    }
}
