using System.ComponentModel.DataAnnotations;

namespace PedidosApiRest.Models
{
    public class Usuario:EntidadBase
    {
        [StringLength(20)]
        public string NombreUsuario { get; set; } = string.Empty;
        [StringLength(20)]
        public string Password { get; set; } = string.Empty;
        [StringLength(100)]
        public string NombresCompletos { get; set; } = string.Empty;
    }
}
