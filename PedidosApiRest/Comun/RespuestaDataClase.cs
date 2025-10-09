namespace PedidosApiRest.Comun
{
    public class RespuestaDataClase<TClass>:RespuestaComun
        where TClass : class
    {
        public TClass Datos { get; set; } = default!;
    }
}
