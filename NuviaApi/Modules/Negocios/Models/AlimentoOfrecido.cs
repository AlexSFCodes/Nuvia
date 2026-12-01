using NuviaApi.Modules.Alimentos.Models;

namespace NuviaApi.Modules.Negocios.Models;

public class AlimentoOfrecido
{
    public int IdAlimento { get; set; }
    public int IdUsuario { get; set; }
    public decimal Precio { get; set; }
    public Alimento Alimento { get; set; } = null!;
    public Negocio Negocio { get; set; } = null!;
}
