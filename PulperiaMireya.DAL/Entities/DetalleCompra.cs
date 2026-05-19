using System;
using System.Collections.Generic;
using System.Text;

namespace PulperiaMireya.DAL.Entities
{
    public class DetalleCompra
    {
        public int IdDetalleCompra { get; set; }
        public int IdCompra { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad {  get; set; }
        public double PrecioUnitario { get; set; }
        public double Total {  get; set; }
    }
}
