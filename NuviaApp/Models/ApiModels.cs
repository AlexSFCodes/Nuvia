namespace NuviaApp.Models;

public sealed record TokenResponse(string AccessToken, int ExpiresIn);
public sealed record CuentaHogar(int IdUsuario, string NombreUsuario, string Email,
    decimal Presupuesto, List<string> Restricciones, int TamanoHogar);
public sealed record Alimento(int IdAlimento, string Nombre, string Categoria, string UnidadMedida, decimal Cantidad)
{
    public string Presentacion => $"{Cantidad:0.###} {UnidadMedida} · {Categoria}";
}
public sealed record Oferta(int IdAlimento, int IdUsuario, string NombreNegocio, string Sector, decimal Precio);
public sealed record Compra(int IdCompras, int IdUsuarioComprador, int IdAlimento, int IdUsuario,
    string NombreAlimento, string Categoria, string UnidadMedida, decimal Cantidad,
    string NombreNegocio, string Sector, decimal Precio, bool Comprado, DateTimeOffset FechaAnadido);
