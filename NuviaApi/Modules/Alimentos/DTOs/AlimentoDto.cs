namespace NuviaApi.Modules.Alimentos.DTOs;

public class AlimentoDto
{
    public int IdAlimento { get; set; }
    public required string Nombre { get; set; }
    public required string Categoria { get; set; }
    public required string UnidadMedida { get; set; }
    public decimal Cantidad { get; set; }
}
