using PedidosApiRest.Models;

namespace PedidosApiRest.Extensiones
{
    public static class WebExtensions
    {
        public static List<T> OrdenarDescendente<T>(this List<T> lista)
            where T : EntidadBase
        {
            return lista
                .OrderByDescending(x=>x.Id)
                .ToList();
        }

        public static List<T> Filtrar<T>(this List<T> lista, int valor)
            where T : EntidadBase
        {
            return lista
                .Where(x => x.Id >= valor)
                .ToList();
        }
    }
}
