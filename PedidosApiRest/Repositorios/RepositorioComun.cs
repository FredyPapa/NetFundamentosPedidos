using Microsoft.EntityFrameworkCore;
using PedidosApiRest.Database;
using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioComun<T>: IRepositorioComun<T>
    where T : EntidadBase
    {
        protected List<T> Lista { get; set; } = new();

        protected PedidosDbContext Context;
        protected RepositorioComun(PedidosDbContext context)
        {
            Context = context;
        }

        public async virtual Task AgregarAsync(T item)
        {
            Console.WriteLine("Se agregó el item a la colección");
            Context.Set<T>().Add(item);
            await Context.SaveChangesAsync();
        }

        public async Task<T> ObtenerPorIdAsync(int id)
        {
            var resultado = await Context.Set<T>().FindAsync(id);
            if (resultado is null)
            {
                throw new ArgumentException($"No se encontró el registro de {typeof(T).Name} con valor {id}");
            }
            return await Task.FromResult(resultado);
        }

        public async Task<List<T>> ListarTodosAsync()
        {
            return await Context.Set<T>().ToListAsync();
        }

        public int Count => Context.Set<T>().Count();

    }
}
