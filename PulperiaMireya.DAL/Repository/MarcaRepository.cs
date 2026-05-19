using Microsoft.Data.SqlClient;
using PulperiaMireya.DAL.Configuration;
using PulperiaMireya.DAL.Entities;
using System;
using System.Collections.Generic;

namespace PulperiaMireya.DAL.Repository
{
    public class Marca_Repository
    {
        public void RegistrarLista(List<Marca> lista)
        {
            try
            {
                using (SqlConnection connection = DBConnection.Connect())
                {
                    connection.Open();

                    foreach (var marca in lista)
                    {
                        string sql = "INSERT INTO Marca (Nombre) VALUES (@Nombre)";
                        SqlCommand cmd = new SqlCommand(sql, connection);
                        cmd.Parameters.AddWithValue("@Nombre", marca.Nombre);
                        cmd.ExecuteNonQuery();
                    }

                    connection.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Marca> ObtenerLista()
        {
            List<Marca> marcas = new List<Marca>();

            try
            {
                using (SqlConnection connection = DBConnection.Connect())
                {
                    connection.Open();

                    string sql = "SELECT * FROM Marca";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        marcas.Add(new Marca
                        {
                            IdMarca = Convert.ToInt32(reader["IdMarca"]),
                            Nombre = reader["Nombre"].ToString()
                        });
                    }

                    connection.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }

            return marcas;
        }

        public void Editar(Marca marca)
        {
            try
            {
                using (SqlConnection connection = DBConnection.Connect())
                {
                    connection.Open();

                    string sql = "UPDATE Marca SET Nombre = @Nombre WHERE IdMarca = @IdMarca";
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@Nombre", marca.Nombre);
                    cmd.Parameters.AddWithValue("@IdMarca", marca.IdMarca);
                    cmd.ExecuteNonQuery();

                    connection.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Eliminar(int idMarca)
        {
            try
            {
                using (SqlConnection connection = DBConnection.Connect())
                {
                    connection.Open();

                    string sql = "DELETE FROM Marca WHERE IdMarca = @IdMarca";
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@IdMarca", idMarca);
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
