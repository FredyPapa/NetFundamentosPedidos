using PedidosApiRest.Database;
using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioProductos:RepositorioComun<Producto>, IRepositorioProductos
    {
        public RepositorioProductos(PedidosDbContext context) : base(context)
        {
        }

        public async Task AgregarAsync(Producto elemento, string mensaje)
        {
            await base.AgregarAsync(elemento);
            Console.WriteLine($"El mensaje fue: {mensaje}");
        }
    }
}
