namespace NuviaApi.Modules.Auth.Controllers;

using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuviaApi.Modules.Auth.Services;
using NuviaApi.Modules.Auth.DTOs;
using NuviaApi.Modules.Auth.Exceptions;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    readonly private AuthService _Authservice;
    public AuthController(AuthService auth){
        _Authservice = auth;
    }
    [AllowAnonymous]
    [HttpPost("register")]
    public IActionResult register(RegisterDto registerDto)
    {
        try
        {
            _Authservice.Register(registerDto);
            return StatusCode(201);
        }
        catch (CorreoYaRegistradoException exception)
        {
            return Conflict(new { mensaje = exception.Message });
        }
    }
    [AllowAnonymous]
    [HttpPost("login")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult login(LoginDto loginDto)
    {
        try
        {
            var usuario = _Authservice.Login(loginDto);
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString(CultureInfo.InvariantCulture)),
                new Claim(ClaimTypes.Name, usuario.nombreUsuario),
                new Claim(ClaimTypes.Email, usuario.email)
            }, BearerTokenDefaults.AuthenticationScheme);

            return SignIn(new ClaimsPrincipal(identity), BearerTokenDefaults.AuthenticationScheme);
        }
        catch (CredencialesIncorrectasException exception)
        {
            return Unauthorized(new { mensaje = exception.Message });
        }
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var nombreUsuario = User.FindFirstValue(ClaimTypes.Name);
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out var idUsuario)
            || nombreUsuario is null || email is null)
        {
            return Unauthorized();
        }

        return Ok(new UsuarioAutenticadoDto
        {
            IdUsuario = idUsuario,
            nombreUsuario = nombreUsuario,
            email = email
        });
    }
}
