using System;
using System.Collections.Generic;
using System.Text;

namespace PulperiaMireya.DAL.Entities
{
    internal class Inventario
    {
        public int IdInventario { get; set; }
        public int IdProducto { get; set; }
        public int StockActual { get; set; }
        public int StockMaximo { get; set; }
        public int StockMinimo { get; set; }
    }
}
