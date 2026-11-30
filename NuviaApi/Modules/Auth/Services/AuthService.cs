namespace NuviaApi.Modules.Auth.Services;
using NuviaApi.Modules.Auth.DTOs;
using NuviaApi.Modules.Auth.Exceptions;
using NuviaApi.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NuviaApi.Modules.Auth.Models;

public class AuthService
{
    private readonly NuviaDbContext _dbContexts;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public AuthService(NuviaDbContext dbContext, IPasswordHasher<Usuario> passwordHasher)
    {
        _dbContexts = dbContext;
        _passwordHasher = passwordHasher;
    }

    public void Register(RegisterDto registerDto)
    {
        if (registerDto == null)
        {
            throw new ArgumentNullException(nameof(registerDto));
        }
        if( _dbContexts.Usuarios.Any(u => u.email == registerDto.email))
        {
            throw new CorreoYaRegistradoException();

        }
        Usuario usuario = new Usuario
        {
            nombreUsuario = registerDto.nombreUsuario,
            email = registerDto.email,
            passwordHash = string.Empty // Se asignará el hash de la contraseña más adelante
        };
        usuario.passwordHash = _passwordHasher.HashPassword(usuario, registerDto.password);

        _dbContexts.Usuarios.Add(usuario);
        try
        {
            _dbContexts.SaveChanges();
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is SqlException { Number: 2601 or 2627 } sqlException
            && sqlException.Message.Contains("'IX_Usuarios_email'", StringComparison.Ordinal))
        {
            _dbContexts.Entry(usuario).State = EntityState.Detached;
            throw new CorreoYaRegistradoException();
        }
    }

    public UsuarioAutenticadoDto Login(LoginDto loginDto)
    {
        if (loginDto == null)
        {
            throw new ArgumentNullException(nameof(loginDto));
        }

        var usuario = _dbContexts.Usuarios.FirstOrDefault(u => u.email == loginDto.email);
        if (usuario is null)
        {
            throw new CredencialesIncorrectasException();
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(usuario, usuario.passwordHash, loginDto.password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            throw new CredencialesIncorrectasException();
        }

        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.passwordHash = _passwordHasher.HashPassword(usuario, loginDto.password);
            _dbContexts.SaveChanges();
        }

        return new UsuarioAutenticadoDto
        {
            IdUsuario = usuario.IdUsuario,
            nombreUsuario = usuario.nombreUsuario,
            email = usuario.email
        };
    }
}
