namespace ExploradorBaasAuth.Aplicacion.Errores;

public sealed class ApiException : Exception
{
    public int CodigoHttp { get; }

    public ApiException(string mensaje, int codigoHttp = 400, Exception? inner = null)
        : base(mensaje, inner)
    {
        CodigoHttp = codigoHttp;
    }
}
