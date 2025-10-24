using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosWinApp.Dto
{
    public class ClienteDto
    {
        public int Id { get; set; }
        public string Nombres { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string? Direccion { get; set; }
        public int TipoCliente { get; set; }
        public string TipoClienteString => TipoCliente == 0 ? "Persona Natural" : "Persona Jurídica";
    }
}
