namespace PedidosApiRest.Dto
{
    public class PedidoItemDto
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public Decimal PrecioUnitario { get; set; }
    }
}
