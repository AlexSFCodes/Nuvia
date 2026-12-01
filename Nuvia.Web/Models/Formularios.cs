using System.ComponentModel.DataAnnotations;

namespace Nuvia.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Escribe tu correo.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [Display(Name = "Correo")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe tu contraseña.")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Escribe tu nombre.")]
    [MaxLength(50, ErrorMessage = "El nombre admite hasta 50 caracteres.")]
    [Display(Name = "Nombre")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe tu correo.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [MaxLength(80, ErrorMessage = "El correo admite hasta 80 caracteres.")]
    [Display(Name = "Correo")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe una contraseña.")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;
}

public class HogarFormViewModel
{
    [Display(Name = "Presupuesto semanal")]
    public string Presupuesto { get; set; } = "0.00";

    [Display(Name = "Restricciones")]
    public string RestriccionesTexto { get; set; } = string.Empty;

    [Display(Name = "Tamaño del hogar")]
    public int TamanoHogar { get; set; } = 1;
}

public class CatalogoPagina
{
    public string? Nombre { get; set; }
    public bool Busqueda { get; set; }
    public List<AlimentoItem> Alimentos { get; set; } = [];
}

public class DetalleAlimentoPagina
{
    public required AlimentoItem Alimento { get; set; }
    public List<OfertaItem> Ofertas { get; set; } = [];
    public string? ErrorOfertas { get; set; }
}
