namespace PedidosApiRest.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombres { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string? Direccion { get; set; }
        public TipoClienteEnum TipoCliente { get; set; }
    }
}
