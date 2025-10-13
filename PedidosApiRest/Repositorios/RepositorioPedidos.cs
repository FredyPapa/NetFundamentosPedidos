using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioPedidos:RepositorioComun<Pedido>, IRepositorioPedidos
    {
        public override async Task AgregarAsync(Pedido item)
        {
            await base.AgregarAsync(item);
            item.NumeroPedido = $"PED-{Count:0000}";
        }
    }
}
