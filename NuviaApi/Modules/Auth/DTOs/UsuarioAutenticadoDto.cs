namespace NuviaApi.Modules.Auth.DTOs;

public class UsuarioAutenticadoDto
{
    public int IdUsuario { get; set; }
    public required string nombreUsuario { get; set; }
    public required string email { get; set; }
}
