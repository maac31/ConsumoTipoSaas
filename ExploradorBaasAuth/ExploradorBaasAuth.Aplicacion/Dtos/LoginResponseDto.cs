namespace ExploradorBaasAuth.Aplicacion.Dtos;

public sealed class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
}
