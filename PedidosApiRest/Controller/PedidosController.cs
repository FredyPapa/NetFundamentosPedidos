using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PedidosApiRest.Comun;
using PedidosApiRest.Dto;
using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly IRepositorioPedidos _repositorio;
        private readonly IRepositorioClientes _repoClientes;
        private readonly IRepositorioProductos _repoProductos;

        public PedidosController(IRepositorioPedidos repositorio, IRepositorioClientes repoClientes, IRepositorioProductos repoProductos)
        {
            _repositorio = repositorio;
            _repoClientes = repoClientes;
            _repoProductos = repoProductos;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var response = new RespuestaData<List<Pedido>>();

            try
            {
                response.Data = await _repositorio.ListarTodosAsync();
                response.Resultado = true;
            }
            catch (Exception ex)
            {
                response.Mensaje = ex.Message;
            }

            return response.Resultado ? Ok(response) : BadRequest(response);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PedidoDto request)
        {
            var response = new RespuestaComun();
            //
            try
            {
                //Buscamos el cliente en base al ID
                var cliente = await _repoClientes.ObtenerPorIdAsync(request.ClienteId);

                var pedido = new Pedido();
                pedido.Cliente = cliente;

                var items = new List<PedidoItem>();
                //Hacemos un foreach por la clase PedidoDto con los Items
                foreach (var itemDto in request.Productos)
                {
                    //Buscamos el producto de la lista
                    var producto = await _repoProductos.ObtenerPorIdAsync(itemDto.ProductoId);

                    items.Add(new PedidoItem()
                    {
                        Producto = producto,
                        PrecioUnitario = itemDto.PrecioUnitario,
                        Cantidad = itemDto.Cantidad,
                        SubTotal = itemDto.Cantidad * itemDto.PrecioUnitario
                    });
                }

                pedido.Productos = items;
                pedido.Total = items.Sum(i => i.SubTotal);

                await _repositorio.AgregarAsync(pedido);

                response.Resultado = true;
                response.Mensaje = $"Pedido N° {pedido.NumeroPedido} creado exitosamente";
            }
            catch (Exception ex)
            {
                response.Mensaje = ex.Message;
            }
            //
            return response.Resultado ? Ok(response) : BadRequest(response);
        }
    }
}
