using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioProductos:RepositorioComun<Producto>, IRepositorioProductos
    {
        public RepositorioProductos()
        {
            Lista = new()
            {
                new(){Id=1, Nombre="Teclado",Precio=49.90m},
                new(){Id=2, Nombre="Mouse",Precio=29.70m},
                new(){Id=3, Nombre="Webcam",Precio=120.70m}
            };
        }

        public async Task AgregarAsync(Producto elemento, string mensaje)
        {
            await base.AgregarAsync(elemento);
            Console.WriteLine($"El mensaje fue: {mensaje}");
        }
    }
}
