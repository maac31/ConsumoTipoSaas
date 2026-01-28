namespace ExploradorBaasAuth.Aplicacion.Errores;

public sealed class NoAutorizadoException : Exception
{
    public NoAutorizadoException(string mensaje) : base(mensaje) { }
}
