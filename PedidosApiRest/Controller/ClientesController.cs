using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PedidosApiRest.Comun;
using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;

namespace PedidosApiRest.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly IRepositorioClientes _repositorio;

        public ClientesController(IRepositorioClientes repositorio)
        {
            _repositorio = repositorio;
        }

        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var response = new RespuestaData<List<Cliente>>();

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

        [HttpGet("filtrar")]
        public async Task<IActionResult> Obtener(string filtro)
        {
            var response = new RespuestaData<List<Cliente>>();

            try
            {
                response.Data = await _repositorio.BuscarClientesAsync(filtro);
                response.Resultado = true;
            }
            catch (Exception ex)
            {
                response.Mensaje = ex.Message;
            }

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar(Cliente request)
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
