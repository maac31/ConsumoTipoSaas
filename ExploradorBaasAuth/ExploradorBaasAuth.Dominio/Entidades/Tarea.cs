namespace ExploradorBaasAuth.Dominio.Entidades;

public sealed class Tarea
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public string Titulo { get; set; } = string.Empty;
    public bool Completada { get; set; }

    public DateTime FechaCreacionUtc { get; set; } = DateTime.UtcNow;
}
