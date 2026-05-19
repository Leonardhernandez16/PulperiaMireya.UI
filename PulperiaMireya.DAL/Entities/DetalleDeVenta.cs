using System;
using System.Collections.Generic;
using System.Text;

namespace PulperiaMireya.DAL.Entities
{
    public class DetalleDeVenta
    {
        public int IdDetalleDeVenta {  get; set; }
        public int IdPoducto { get; set; }
        public int IdVenta { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario{ get; set; }
        public decimal Total { get; set; }
    }
}
