using ExploradorBaasAuth.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ExploradorBaasAuth.Infraestructura.Persistencia;

public sealed class ExploradorBaasAuthDbContext : DbContext
{
    public ExploradorBaasAuthDbContext(DbContextOptions<ExploradorBaasAuthDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Tarea> Tareas => Set<Tarea>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entidad =>
        {
            entidad.ToTable("usuarios");
            entidad.HasKey(x => x.Id);

            entidad.Property(x => x.NombreUsuario).HasMaxLength(80).IsRequired();
            entidad.HasIndex(x => x.NombreUsuario).IsUnique();

            entidad.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
            entidad.Property(x => x.FechaCreacionUtc).IsRequired();
        });

        modelBuilder.Entity<Tarea>(entidad =>
        {
            entidad.ToTable("tareas");
            entidad.HasKey(x => x.Id);

            entidad.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
            entidad.Property(x => x.Completada).IsRequired();
            entidad.Property(x => x.FechaCreacionUtc).IsRequired();

            entidad.HasOne(x => x.Usuario)
                .WithMany(x => x.Tareas)
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
