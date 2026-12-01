using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuviaApi.Modules.Negocios.Services;

namespace NuviaApi.Modules.Negocios.Controllers;

[ApiController]
[Authorize]
[Route("api/negocios")]
public class NegocioController : ControllerBase
{
    private readonly NegocioService _negocioService;

    public NegocioController(NegocioService negocioService)
    {
        _negocioService = negocioService;
    }

    [HttpGet("{idUsuario:int:min(1)}")]
    public async Task<IActionResult> ObtenerPorId(int idUsuario, CancellationToken cancellationToken)
    {
        var negocio = await _negocioService.ObtenerPorIdAsync(idUsuario, cancellationToken);
        return negocio is null
            ? NotFound(new { mensaje = "El negocio no existe." })
            : Ok(negocio);
    }
}
