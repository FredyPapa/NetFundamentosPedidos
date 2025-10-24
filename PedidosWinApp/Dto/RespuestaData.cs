using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosWinApp.Dto
{
    public class RespuestaComun
    {
        public string Mensaje { get; set; } = null!;
        public bool Resultado { get; set; }
    }
    public class RespuestaData<T>:RespuestaComun
    {
        public T Data { get; set; } = default!;
    }
}
