using System.Net;
using ExploradorBaasAuth.Aplicacion.Errores;

namespace ExploradorBaasAuth.Api.Middlewares;

public sealed class MiddlewareErrores
{
    private readonly RequestDelegate _next;

    public MiddlewareErrores(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (NoAutorizadoException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await context.Response.WriteAsJsonAsync(new { mensaje = ex.Message });
        }
        catch (ApiException ex)
        {
            context.Response.StatusCode = ex.CodigoHttp;
            await context.Response.WriteAsJsonAsync(new { mensaje = ex.Message });
        }
        catch (Exception)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await context.Response.WriteAsJsonAsync(new { mensaje = "Error interno inesperado." });
        }
    }
}
