using PedidosApiRest.Models;

namespace PedidosApiRest.Dto
{
    public class PedidoDto
    {
        public int ClienteId { get; set; }
        public List<PedidoItemDto> Productos { get; set; } = new();
    }
}
