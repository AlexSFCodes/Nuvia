using Microsoft.AspNetCore.Mvc;
using Nuvia.Web.Models;

namespace Nuvia.Web.Services;

public static class SesionNuvia
{
    public const string Token = "AccessToken";
    public const string Nombre = "NombreUsuario";

    public static bool EstaActiva(HttpContext http) =>
        !string.IsNullOrEmpty(http.Session.GetString(Token));

    public static void Iniciar(HttpContext http, string token, string nombre)
    {
        http.Session.SetString(Token, token);
        http.Session.SetString(Nombre, nombre);
    }

    public static void Cerrar(HttpContext http) => http.Session.Clear();

    public static IActionResult? SiNoAutorizado<T>(Controller controller, ApiResult<T> resultado)
    {
        if (resultado.Status != StatusCodes.Status401Unauthorized)
        {
            return null;
        }

        Cerrar(controller.HttpContext);
        controller.TempData["Error"] = "Tu sesión expiró. Vuelve a iniciar sesión.";
        return controller.RedirectToAction("Login", "Auth");
    }
}
