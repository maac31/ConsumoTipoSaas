using System.Security.Claims;
using ExploradorBaasAuth.Aplicacion.Dtos;
using ExploradorBaasAuth.Aplicacion.Errores;
using ExploradorBaasAuth.Dominio.Entidades;
using ExploradorBaasAuth.Infraestructura.Persistencia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExploradorBaasAuth.Api.Controllers;

[ApiController]
[Route("api/tareas")]
[Authorize]
public sealed class TareasController : ControllerBase
{
    private readonly ExploradorBaasAuthDbContext _db;

    public TareasController(ExploradorBaasAuthDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<TareaDto>>> ObtenerMisTareas(CancellationToken cancellationToken)
    {
        int usuarioId = ObtenerUsuarioIdDesdeToken();

        var tareas = await _db.Tareas
            .Where(x => x.UsuarioId == usuarioId)
            .OrderByDescending(x => x.Id)
            .Select(x => new TareaDto
            {
                Id = x.Id,
                Titulo = x.Titulo,
                Completada = x.Completada,
                FechaCreacionUtc = x.FechaCreacionUtc
            })
            .ToListAsync(cancellationToken);

        return Ok(tareas);
    }

    [HttpPost]
    public async Task<ActionResult<TareaDto>> Crear([FromBody] TareaCrearDto dto, CancellationToken cancellationToken)
    {
        int usuarioId = ObtenerUsuarioIdDesdeToken();

        string titulo = (dto.Titulo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ApiException("El título es obligatorio.", 400);

        var tarea = new Tarea
        {
            UsuarioId = usuarioId,
            Titulo = titulo,
            Completada = false
        };

        _db.Tareas.Add(tarea);
        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new TareaDto
        {
            Id = tarea.Id,
            Titulo = tarea.Titulo,
            Completada = tarea.Completada,
            FechaCreacionUtc = tarea.FechaCreacionUtc
        });
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TareaDto>> Actualizar([FromRoute] int id, [FromBody] TareaActualizarDto dto, CancellationToken cancellationToken)
    {
        int usuarioId = ObtenerUsuarioIdDesdeToken();

        var tarea = await _db.Tareas.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId, cancellationToken);
        if (tarea is null)
            throw new ApiException("Tarea no encontrada.", 404);

        string titulo = (dto.Titulo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ApiException("El título es obligatorio.", 400);

        tarea.Titulo = titulo;
        tarea.Completada = dto.Completada;

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(new TareaDto
        {
            Id = tarea.Id,
            Titulo = tarea.Titulo,
            Completada = tarea.Completada,
            FechaCreacionUtc = tarea.FechaCreacionUtc
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar([FromRoute] int id, CancellationToken cancellationToken)
    {
        int usuarioId = ObtenerUsuarioIdDesdeToken();

        var tarea = await _db.Tareas.FirstOrDefaultAsync(x => x.Id == id && x.UsuarioId == usuarioId, cancellationToken);
        if (tarea is null)
            throw new ApiException("Tarea no encontrada.", 404);

        _db.Tareas.Remove(tarea);
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private int ObtenerUsuarioIdDesdeToken()
    {
        string? valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(valor, out int usuarioId))
            throw new NoAutorizadoException("Token inválido o sin usuario.");

        return usuarioId;
    }
}
