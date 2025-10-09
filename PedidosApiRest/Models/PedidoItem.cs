namespace PedidosApiRest.Models
{
    public class PedidoItem: EntidadBase
    {
        public Producto Producto { get; set; } = null!;
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public decimal SubTotal { get; set; }
    }
}
