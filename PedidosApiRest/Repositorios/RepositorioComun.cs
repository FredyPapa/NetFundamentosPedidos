using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioComun<T>: IRepositorioComun<T>
    where T : EntidadBase
    {
        protected List<T> Lista { get; set; } = new();

        private T _value = default!;

        public virtual void Agregar( T item)
        {
            Console.WriteLine("Se agregó el item a la colección");
            item.Id = Lista.Count+1;
            Lista.Add(item);
        }

        public T BuscarPorId(int id)
        {
            var resultado = Lista.FirstOrDefault(parametro => parametro.Id==id);
            if(resultado is null)
            {
                throw new ArgumentException($"No se encontró el registro de {typeof(T).Name} con valor {id}");
            }
            return resultado;
        }

        public List<T> ListarTodos()
        {
            return Lista;
        }

        public async Task AgregarAsync(T item)
        {
            Console.WriteLine("Se agregó el item a la colección");
            item.Id = Lista.Count + 1;
            Lista.Add(item);
            await Task.CompletedTask;
        }

        public async Task<T> ObtenerPorIdAsync(int id)
        {
            var resultado = Lista.FirstOrDefault(parametro => parametro.Id == id);
            if (resultado is null)
            {
                throw new ArgumentException($"No se encontró el registro de {typeof(T).Name} con valor {id}");
            }
            return await Task.FromResult(resultado);
        }

        public async Task<List<T>> ListarTodosAsync()
        {
            return await Task.FromResult(Lista);
        }

        public int Count => Lista.Count;

    }
}
