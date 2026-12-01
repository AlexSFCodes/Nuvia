namespace NuviaApi.Modules.Hogares.DTOs;

public class CuentaHogarDto
{
    public int IdUsuario { get; set; }
    public required string NombreUsuario { get; set; }
    public required string Email { get; set; }
    public decimal Presupuesto { get; set; }
    public required List<string> Restricciones { get; set; }
    public int TamanoHogar { get; set; }
}
