namespace NuviaApi.Modules.Negocios.DTOs;

public class AlimentoOfrecidoDto
{
    public int IdAlimento { get; set; }
    public int IdUsuario { get; set; }
    public required string NombreNegocio { get; set; }
    public required string Sector { get; set; }
    public decimal Precio { get; set; }
}
