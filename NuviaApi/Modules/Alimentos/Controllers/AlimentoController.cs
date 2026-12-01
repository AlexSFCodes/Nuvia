using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuviaApi.Modules.Alimentos.Services;

namespace NuviaApi.Modules.Alimentos.Controllers;

[ApiController]
[Authorize]
[Route("api/alimentos")]
public class AlimentoController : ControllerBase
{
    private readonly AlimentoService _alimentoService;

    public AlimentoController(AlimentoService alimentoService)
    {
        _alimentoService = alimentoService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerCatalogo(
        [FromQuery, StringLength(100)] string? nombre, CancellationToken cancellationToken)
    {
        return Ok(await _alimentoService.ObtenerCatalogoAsync(nombre, cancellationToken));
    }

    [HttpGet("{idAlimento:int:min(1)}")]
    public async Task<IActionResult> ObtenerPorId(int idAlimento, CancellationToken cancellationToken)
    {
        var alimento = await _alimentoService.ObtenerPorIdAsync(idAlimento, cancellationToken);
        return alimento is null
            ? NotFound(new { mensaje = "El alimento no existe." })
            : Ok(alimento);
    }
}
