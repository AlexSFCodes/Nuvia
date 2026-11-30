namespace NuviaApi.Modules.Auth.Exceptions;

public class CredencialesIncorrectasException : Exception
{
    public CredencialesIncorrectasException()
        : base("Tiene correo o contraseña incorrectos")
    {
    }
}
