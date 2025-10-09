namespace PedidosApiRest.Models
{
    public class Pedido: EntidadBase
    {
        public string NumeroPedido { get; set; } = null!;
        public Cliente Cliente { get; set; } = null!;
        public List<PedidoItem> Productos { get; set; } = new();
        public decimal Total { get; set; }
    }
}
