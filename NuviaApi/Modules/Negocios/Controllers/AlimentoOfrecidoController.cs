using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuviaApi.Modules.Negocios.Services;

namespace NuviaApi.Modules.Negocios.Controllers;

[ApiController]
[Authorize]
[Route("api/alimentos/{idAlimento:int:min(1)}/negocios")]
public class AlimentoOfrecidoController : ControllerBase
{
    private readonly AlimentoOfrecidoService _alimentoOfrecidoService;

    public AlimentoOfrecidoController(AlimentoOfrecidoService alimentoOfrecidoService)
    {
        _alimentoOfrecidoService = alimentoOfrecidoService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerPorAlimento(int idAlimento, CancellationToken cancellationToken)
    {
        var ofertas = await _alimentoOfrecidoService.ObtenerPorAlimentoAsync(idAlimento, cancellationToken);
        return ofertas is null
            ? NotFound(new { mensaje = "El alimento no existe." })
            : Ok(ofertas);
    }
}
