using PedidosApiRest.Database;
using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioPedidos:RepositorioComun<Pedido>, IRepositorioPedidos
    {
        public RepositorioPedidos(PedidosDbContext context) : base(context)
        {
        }

        public override async Task AgregarAsync(Pedido item)
        {
            item.NumeroPedido = $"PED-{Count+1:0000}";
            await base.AgregarAsync(item);
        }
    }
}
