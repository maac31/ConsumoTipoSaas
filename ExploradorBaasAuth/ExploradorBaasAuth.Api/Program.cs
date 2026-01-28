using System.Text;
using ExploradorBaasAuth.Api.Middlewares;
using ExploradorBaasAuth.Infraestructura.Persistencia;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core + MySQL
string? cadenaMySql = builder.Configuration.GetConnectionString("MySql");
builder.Services.AddDbContext<ExploradorBaasAuthDbContext>(opciones =>
{
    opciones.UseMySql(cadenaMySql, ServerVersion.AutoDetect(cadenaMySql));
});

// JWT
string jwtKey = builder.Configuration["Jwt:Key"] ?? throw new Exception("Falta Jwt:Key");
string issuer = builder.Configuration["Jwt:Issuer"] ?? "ExploradorBaasAuth";
string audience = builder.Configuration["Jwt:Audience"] ?? "ExploradorBaasAuth";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<MiddlewareErrores>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
