namespace PedidosApiRest.Models
{
    public class Producto: EntidadBase
    {
        public string Nombre { get; set; } = null!;
        public decimal Precio {  get; set; }
    }
}
