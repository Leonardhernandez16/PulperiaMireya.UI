using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace PulperiaMireya.DAL.Configuration
{
    public class DBConnection
    {
        //campo donde definimos la cadena de conexion a la BD
        private static string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=PulperiaMireya;Trusted_Connection=true;TrustServerCertificate=True";

        //Metodo para retornar la cadena de conexion en tipo SqlConnection
        public static SqlConnection Connect()
        {
            return new SqlConnection(connectionString);
        }
    }
}
