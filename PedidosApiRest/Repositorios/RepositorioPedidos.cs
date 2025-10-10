using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioPedidos:RepositorioComun<Pedido>, IRepositorioPedidos
    {
        public override void Agregar(Pedido item)
        {
            base.Agregar(item);
            item.NumeroPedido = $"PED-{Count:0000}";
        }
    }
}
