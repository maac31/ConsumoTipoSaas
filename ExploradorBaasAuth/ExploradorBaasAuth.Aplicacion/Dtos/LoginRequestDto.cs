namespace ExploradorBaasAuth.Aplicacion.Dtos;

public sealed class LoginRequestDto
{
    public string NombreUsuario { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
