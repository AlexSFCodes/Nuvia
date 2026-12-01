namespace NuviaApi.Modules.Auth.Exceptions;

public class CorreoYaRegistradoException : Exception
{
    public CorreoYaRegistradoException()
        : base("El correo electrónico ya está registrado.")
    {
    }
}
