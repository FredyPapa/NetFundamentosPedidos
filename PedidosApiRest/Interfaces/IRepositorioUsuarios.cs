using PedidosApiRest.Models;

namespace PedidosApiRest.Interfaces
{
    public interface IRepositorioUsuarios:IRepositorioComun<Usuario>
    {
        Task<bool> LoginAsync(string usuario, string password);
    }
}
