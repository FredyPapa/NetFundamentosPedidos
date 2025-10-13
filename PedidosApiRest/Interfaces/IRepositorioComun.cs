using PedidosApiRest.Models;

namespace PedidosApiRest.Interfaces
{
    public interface IRepositorioComun<T>
        where T:EntidadBase
    {
        Task AgregarAsync(T item);
        Task<T> ObtenerPorIdAsync(int id);
        Task<List<T>> ListarTodosAsync();
        int Count { get; }
    }
}
