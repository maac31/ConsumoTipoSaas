using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExploradorBaasAuth.Aplicacion.Dtos;
using ExploradorBaasAuth.Aplicacion.Errores;
using ExploradorBaasAuth.Dominio.Entidades;
using ExploradorBaasAuth.Infraestructura.Persistencia;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ExploradorBaasAuth.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly ExploradorBaasAuthDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(ExploradorBaasAuthDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        string nombreUsuario = (request.NombreUsuario ?? "").Trim();
        string password = request.Password ?? "";

        if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
            throw new ApiException("Usuario y contraseña son obligatorios.", 400);

        string hash = CalcularHashSimple(password);

        var usuario = await _db.Usuarios.FirstOrDefaultAsync(x => x.NombreUsuario == nombreUsuario, cancellationToken);

        
        if (usuario is null)
        {
            usuario = new Usuario
            {
                NombreUsuario = nombreUsuario,
                PasswordHash = hash
            };
            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync(cancellationToken);
        }

        
        if (usuario.PasswordHash != hash)
            throw new NoAutorizadoException("Credenciales inválidas.");

        string token = GenerarToken(usuario);

        return Ok(new LoginResponseDto
        {
            Token = token,
            NombreUsuario = usuario.NombreUsuario
        });
    }

    private string GenerarToken(Usuario usuario)
    {
        string jwtKey = _config["Jwt:Key"] ?? throw new Exception("Falta Jwt:Key");
        string issuer = _config["Jwt:Issuer"] ?? "ExploradorBaasAuth";
        string audience = _config["Jwt:Audience"] ?? "ExploradorBaasAuth";
        int minutos = int.TryParse(_config["Jwt:MinutosExpiracion"], out int m) ? m : 120;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.NombreUsuario)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutos),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }

    private static string CalcularHashSimple(string texto)
    {
        
        using var sha = System.Security.Cryptography.SHA256.Create();
        byte[] bytes = Encoding.UTF8.GetBytes(texto);
        byte[] hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
