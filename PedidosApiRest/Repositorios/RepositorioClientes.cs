using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioClientes:RepositorioComun<Cliente>, IRepositorioClientes
    {
        public RepositorioClientes()
        {
            //Constructor de la clase RepositorioClientes
            Lista = new()
            {
                new(){Id=1,Nombres="Fredy",Apellidos="Papa",Direccion="Puente Piedra"},
                new(){Id=2,Nombres="Magda",Apellidos="Vera",Direccion="Puente Piedra"},
                new(){Id=3,Nombres="Magda Tulita",Apellidos="Papa Vera",Direccion="Puente Piedra"}
            };
        }
    }
}
