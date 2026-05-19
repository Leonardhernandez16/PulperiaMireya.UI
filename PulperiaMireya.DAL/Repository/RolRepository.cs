    using Microsoft.Data.SqlClient;
using PulperiaMireya.DAL.Configuration;
using PulperiaMireya.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PulperiaMireya.DAL.Repository
{
    public class Rol_Repository
    {
        // Registro de una lista de categorias en la BD
        public void RegistrarLista(List<Rol> lista)
        {
            try
            {
                using (SqlConnection connection = DBConnection.Connect())
                {
                    // Abrir conexión con la BD
                    connection.Open();

                    foreach (var rol in lista)
                    {
                        //Personalizar el comando a enviar a la BD
                        string sql = "INSERT INTO ROL (Nombre) VALUES (@Nombre)";
                        SqlCommand cmd = new SqlCommand(sql, connection);

                        //Asignacion de valores a los parametros de la consulta T-SQL
                        cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);


                        //Ejecucion del comando
                        cmd.ExecuteNonQuery();

                    }
                    //Cierre de la conexión a  la BD
                    connection.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }

        }


        public List<Rol> ObtenerLista()
        {
            //Definicion de la lista
            List<Rol> ListaRoles = new List<Rol>();

            try
            {
                using (SqlConnection connection = DBConnection.Connect())
                {
                    connection.Open();

                    //Personalizar el comando
                    string sql = "SELECT * FROM Rol";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    //Capturando los registros que vienen de la base de datos
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        var rol = new Rol()
                        {
                            IdRol = reader["IdRol"].ToString(),
                            Nombre = reader["Nombre"].ToString()

                        };

                        ListaRoles.Add(rol);
                    }

                    connection.Close();

                    return ListaRoles;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void Editar(Rol rol)
        {
            try
            {
                using (SqlConnection connection = DBConnection.Connect())
                {
                    connection.Open();

                    string sql = "UPDATE Rol SET Nombre = @Nombre WHERE IdRol = @IdRol";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);
                    cmd.Parameters.AddWithValue("@IdRol", rol.IdRol);

                    cmd.ExecuteNonQuery();

                    connection.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Eliminar(int idRol)
        {
            try
            {
                using (SqlConnection connection = DBConnection.Connect())
                {
                    connection.Open();

                    string sql = "DELETE FROM Rol WHERE IdRol = @IdRol";
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@IdRol", idRol);

                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
