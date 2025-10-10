using PedidosApiRest.Models;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioPedidos:RepositorioComun<Pedido>
    {
        public override void Agregar(Pedido item)
        {
            base.Agregar(item);
            item.NumeroPedido = $"PED-{Count:0000}";
        }
    }
}
