# Consumo tipo BaaS con autenticación simulada (token)

Proyecto fullstack con login, emisión de token, CRUD de tareas y protección de rutas.
- Backend: ASP.NET Core (.NET 8) + JWT + EF Core + MySQL
- Frontend: Angular 

## Requisitos
- .NET SDK 8
- Node 24 LTS + npm
- MySQL 8.x

---

# Backend

## Arquitectura por capas
- **ExploradorBaasAuth.Api**: Controllers, Swagger, middleware de errores, Auth/Authorization.
- **ExploradorBaasAuth.Aplicacion**: DTOs, excepciones.
- **ExploradorBaasAuth.Dominio**: Entidades (Usuario, Tarea).
- **ExploradorBaasAuth.Infraestructura**: DbContext (MySQL / EF Core).

## Base de datos
### Script SQL 
Ejecuta:
- `scripts/01_schema.sql`
