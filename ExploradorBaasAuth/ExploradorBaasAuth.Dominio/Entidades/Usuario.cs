namespace ExploradorBaasAuth.Dominio.Entidades;

public sealed class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;

    // Simulado: guardamos hash simple (NO para producción)
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime FechaCreacionUtc { get; set; } = DateTime.UtcNow;

    public List<Tarea> Tareas { get; set; } = new();
}
