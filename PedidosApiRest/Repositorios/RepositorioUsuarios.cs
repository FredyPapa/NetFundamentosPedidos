using Microsoft.EntityFrameworkCore;
using PedidosApiRest.Database;
using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;
using Dapper;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioUsuarios : RepositorioComun<Usuario>, IRepositorioUsuarios
    {
        public RepositorioUsuarios(PedidosDbContext context) : base(context)
        {
        }

        public async Task<bool> LoginAsync(string usuario, string password)
        {
            var connection = Context.Database.GetDbConnection();

            var result = await connection.QueryAsync<Usuario>("uspLogin", commandType: System.Data.CommandType
                .StoredProcedure,
                param: new 
                {
                    NombreUsuario = usuario, 
                    Password = password
                });
            
            var valor = result.Count();

            return valor > 0;
        }

        public override async Task AgregarAsync(Usuario item)
        {
            var connection = Context.Database.GetDbConnection();

            var result = await connection.ExecuteAsync("uspAgregarUsuario", commandType: System.Data.CommandType
                .StoredProcedure,
                param: new
                {
                    item.NombreUsuario,
                    item.Password,
                    item.NombresCompletos
                });
            Console.WriteLine($"Registros afectados: {result}");
        }
    }
}
