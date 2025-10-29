using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CategoriaDAL
    {
        public List<Categoria> GetAll()
        {
            try
            {
                List<Categoria> listaCategorias = new List<Categoria>();
                string connectionString = ConfigurationManager.ConnectionStrings["UAIStreamingConnStr"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT ID_CATEGORIA, DESCRIPCION FROM Categoria ORDER BY DESCRIPCION";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Categoria categoria = new Categoria
                                {
                                    IdCategoria = Convert.ToInt32(reader["ID_CATEGORIA"]),
                                    Descripcion = reader["DESCRIPCION"].ToString()
                                };
                                listaCategorias.Add(categoria);
                            }
                        }
                    }
                }
                return listaCategorias;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public Categoria GetById(int idCategoria)
        {
            try
            {
                Categoria categoria = null;

                string connectionString = ConfigurationManager.ConnectionStrings["UAIStreamingConnStr"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT ID_CATEGORIA, DESCRIPCION FROM Categoria WHERE ID_CATEGORIA = @IdCategoria";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IdCategoria", idCategoria);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                categoria = new Categoria
                                {
                                    IdCategoria = Convert.ToInt32(reader["ID_CATEGORIA"]),
                                    Descripcion = reader["DESCRIPCION"].ToString()
                                };
                            }
                        }
                    }
                }
                return categoria;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
