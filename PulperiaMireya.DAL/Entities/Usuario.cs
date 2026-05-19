using System;
using System.Collections.Generic;
using System.Text;

namespace PulperiaMireya.DAL.Entities
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
        public string NombreUsuario { get; set; }
        public string CorreoElectronico { get; set; }
        public string Contraseña { get; set; }

        public string Telefono { get; set; }

    }
}
