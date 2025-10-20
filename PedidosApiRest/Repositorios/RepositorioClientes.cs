using Microsoft.Data.SqlClient;
using PedidosApiRest.Database;
using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;
using System.Data;

namespace PedidosApiRest.Repositorios
{
    public class RepositorioClientes:RepositorioComun<Cliente>, IRepositorioClientes
    {
        //private readonly SqlConnection _connection;

        //public RepositorioClientes(PedidosDbContext pedidosDbContext, SqlConnection connection)
        public RepositorioClientes(PedidosDbContext pedidosDbContext)
            :base(pedidosDbContext)
        {
            //_connection = connection;
        }

        public async Task<List<Cliente>> BuscarClientesAsync(string nombre)
        {
            var clientes = new List<Cliente>();

            /*
            using(var command = new SqlCommand("SELECT * FROM Clientes WHERE Nombres LIKE @nombre",_connection))
            {
                command.Parameters.AddWithValue("@nombre", $"%{nombre}%");

                using (var reader = await command.ExecuteReaderAsync()) {
                    while (await reader.ReadAsync()) {
                        clientes.Add(new Cliente()
                        {
                            Id = reader.GetInt32("Id"),
                            Nombres = reader.GetString("Nombres"),
                            Apellidos = reader.GetString("Apellidos"),
                            Direccion = reader.GetString("Direccion"),
                            TipoCliente = (TipoClienteEnum)reader.GetInt32("TipoCliente")
                        });
                    }
                }
            }
            */

            return clientes;
        }
    }
}
