using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PedidosApiRest.Comun;
using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly IRepositorioProductos _repositorio;

        public ProductosController(IRepositorioProductos repositorio)
        {
            _repositorio = repositorio;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var response = new RespuestaData<List<Producto>>();

            try
            {
                response.Data = await _repositorio.ListarTodosAsync();
                response.Resultado = true;
            }
            catch (Exception ex)
            {
                response.Mensaje = ex.Message;
            }

            return response.Resultado? Ok(response):BadRequest(response);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Producto request)
        {
            var response = new RespuestaComun();

            try
            {
                await _repositorio.AgregarAsync(request);
                response.Resultado = true;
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
