namespace PedidosWasm.Models
{
    public class BaseResponse
    {
        public string Mensaje { get; set; } = string.Empty;
        public bool Resultado { get; set; }
    }

    public class BaseResponse<T> : BaseResponse
    {
        public T? Data { get; set; }
    }
}
