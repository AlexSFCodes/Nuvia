using NuviaApi.Modules.Auth.Models;
using NuviaApi.Modules.Negocios.Models;

namespace NuviaApi.Modules.Compras.Models;

public class ListaCompra
{
    public int IdCompras { get; set; }
    public int IdUsuarioComprador { get; set; }
    public int IdAlimento { get; set; }
    // IdUsuario identifica al negocio que ofrece el alimento.
    public int IdUsuario { get; set; }
    public decimal Precio { get; set; }
    public bool Comprado { get; set; }
    public DateTimeOffset FechaAnadido { get; set; }
    public Usuario UsuarioComprador { get; set; } = null!;
    public AlimentoOfrecido AlimentoOfrecido { get; set; } = null!;
}
