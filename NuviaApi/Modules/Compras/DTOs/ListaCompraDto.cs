namespace NuviaApi.Modules.Compras.DTOs;

public class ListaCompraDto
{
    public int IdCompras { get; set; }
    public int IdUsuarioComprador { get; set; }
    public int IdAlimento { get; set; }
    public int IdUsuario { get; set; }
    public required string NombreAlimento { get; set; }
    public required string Categoria { get; set; }
    public required string UnidadMedida { get; set; }
    public decimal Cantidad { get; set; }
    public required string NombreNegocio { get; set; }
    public required string Sector { get; set; }
    public decimal Precio { get; set; }
    public bool Comprado { get; set; }
    public DateTimeOffset FechaAnadido { get; set; }
}
