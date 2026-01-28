namespace ExploradorBaasAuth.Aplicacion.Dtos;

public sealed class TareaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public bool Completada { get; set; }
    public DateTime FechaCreacionUtc { get; set; }
}
