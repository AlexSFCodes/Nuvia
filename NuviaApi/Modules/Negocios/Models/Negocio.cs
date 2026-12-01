using NuviaApi.Modules.Auth.Models;

namespace NuviaApi.Modules.Negocios.Models;

public class Negocio
{
    public int IdUsuario { get; set; }
    public required string Sector { get; set; }
    public Usuario Usuario { get; set; } = null!;
}
