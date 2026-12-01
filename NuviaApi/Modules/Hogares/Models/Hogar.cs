using NuviaApi.Modules.Auth.Models;

namespace NuviaApi.Modules.Hogares.Models;

public class Hogar
{
    public int IdUsuario { get; set; }
    public decimal Presupuesto { get; set; }
    public List<string> Restricciones { get; set; } = [];
    public int TamanoHogar { get; set; } = 1;
    public Usuario Usuario { get; set; } = null!;
}
