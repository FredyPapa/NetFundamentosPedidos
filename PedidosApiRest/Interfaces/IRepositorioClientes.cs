using PedidosApiRest.Models;

namespace PedidosApiRest.Interfaces
{
    public interface IRepositorioClientes:IRepositorioComun<Cliente>
    {
        Task<List<Cliente>> BuscarClientesAsync(string nombre);
    }
}
