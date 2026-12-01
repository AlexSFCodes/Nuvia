namespace NuviaApi.Modules.Negocios.DTOs;

public class NegocioDto
{
    public int IdUsuario { get; set; }
    public required string NombreNegocio { get; set; }
    public required string Sector { get; set; }
}
