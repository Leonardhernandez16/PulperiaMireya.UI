using System;
using System.Collections.Generic;
using System.Text;

namespace PulperiaMireya.DAL.Entities
{
    public class Compra
    {
        public int IdCompra {  get; set; }
        public int IdProveedor { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public byte Estado { get; set; }
    }
}
