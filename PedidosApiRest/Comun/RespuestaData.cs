namespace PedidosApiRest.Comun
{
    public class RespuestaData<T>:RespuestaComun
    {
        public T Data { get; set; } = default!;
    }
}
