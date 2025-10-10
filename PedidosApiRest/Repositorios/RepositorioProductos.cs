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

        public void Agregar(Producto elemento, string mensaje)
        {
            base.Agregar(elemento);
            Console.WriteLine($"El mensaje fue: {mensaje}");
        }
    }
}
