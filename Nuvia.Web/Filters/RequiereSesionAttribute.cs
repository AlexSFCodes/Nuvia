using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nuvia.Web.Services;

namespace Nuvia.Web.Filters;

public class RequiereSesionAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!SesionNuvia.EstaActiva(context.HttpContext))
        {
            context.Result = new RedirectToActionResult("Login", "Auth", null);
        }
    }
}
