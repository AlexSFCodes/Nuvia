using System.ComponentModel.DataAnnotations;

namespace NuviaApi.Modules.Compras.DTOs;

public class AgregarCompraDto
{
    [Range(1, int.MaxValue)]
    public required int IdAlimento { get; set; }

    // Es el usuario del negocio seleccionado; el comprador se obtiene del token.
    [Range(1, int.MaxValue)]
    public required int IdUsuario { get; set; }
}
