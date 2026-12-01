namespace NuviaApi.Modules.Alimentos.Models;

public class Alimento
{
    public int IdAlimento { get; set; }
    public required string Nombre { get; set; }
    public required string Categoria { get; set; }
    public required string UnidadMedida { get; set; }
    public decimal Cantidad { get; set; }
}
