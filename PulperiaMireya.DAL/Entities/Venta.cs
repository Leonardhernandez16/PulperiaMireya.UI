using System;
using System.Collections.Generic;
using System.Text;

namespace PulperiaMireya.DAL.Entities
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public int IdUsuario { get; set; } 
        public int IdMetodoDePago { get; set; }
        public string Name { get; set; }
        public string Estado { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;

    }
}
