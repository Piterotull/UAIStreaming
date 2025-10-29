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
    public class PeliculaDAL
    {
        public List<Pelicula> GetAll()
        {
            try
            {
                List<Pelicula> listaPeliculas = new List<Pelicula>();
                string connectionString = ConfigurationManager.ConnectionStrings["UAIStreamingConnStr"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT p.ID_PELICULA, p.ID_CATEGORIA, p.TITULO, p.DESCRIPCION,
                                    p.ANIO_LANZAMIENTO, p.DURACION, p.CALIFICACION, p.FECHA_ALTA,
                                    c.DESCRIPCION AS CATEGORIA_DESCRIPCION
                                    FROM PELICULA p
                                    INNER JOIN CATEGORIA c ON p.ID_CATEGORIA = c.ID_CATEGORIA
                                    ORDER BY p.FECHA_ALTA DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Pelicula pelicula = new Pelicula
                                {
                                    IdPelicula = Convert.ToInt32(reader["ID_PELICULA"]),
                                    IdCategoria = Convert.ToInt32(reader["ID_CATEGORIA"]),
                                    Titulo = reader["TITULO"].ToString(),
                                    Descripcion = reader["DESCRIPCION"].ToString(),
                                    AnioLanzamiento = Convert.ToInt32(reader["ANIO_LANZAMIENTO"]),
                                    Duracion = Convert.ToDecimal(reader["DURACION"]),
                                    Calificacion = Convert.ToInt32(reader["CALIFICACION"]),
                                    FechaAlta = Convert.ToDateTime(reader["FECHA_ALTA"]),
                                    CategoriaDescripcion = reader["CATEGORIA_DESCRIPCION"].ToString()
                                };
                                listaPeliculas.Add(pelicula);
                            }
                        }
                    }
                }
                return listaPeliculas;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void GuardarPelicula(Pelicula pelicula)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["UAIStreamingConnStr"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Pelicula (ID_CATEGORIA, TITULO, DESCRIPCION, ANIO_LANZAMIENTO, DURACION, CALIFICACION, FECHA_ALTA)
                                    VALUES (@IdCategoria, @Titulo, @Descripcion, @AnioLanzamiento, @Duracion, @Calificacion, @FechaAlta);
                                    SELECT SCOPE_IDENTITY()";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IdCategoria", pelicula.IdCategoria);
                        command.Parameters.AddWithValue("@Titulo", pelicula.Titulo);
                        command.Parameters.AddWithValue("@Descripcion", pelicula.Descripcion);
                        command.Parameters.AddWithValue("@AnioLanzamiento", pelicula.AnioLanzamiento);
                        command.Parameters.AddWithValue("@Duracion", pelicula.Duracion);
                        command.Parameters.AddWithValue("@Calificacion", pelicula.Calificacion);
                        command.Parameters.AddWithValue("@FechaAlta", pelicula.FechaAlta);

                        pelicula.IdPelicula = Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void EliminarPelicula(int idPelicula)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["UAIStreamingConnStr"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM Pelicula WHERE ID_PELICULA = @IdPelicula";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // CORRECCIÓN: Cambiar pelicula.IdPelicula por idPelicula
                        command.Parameters.AddWithValue("@IdPelicula", idPelicula);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void ActualizarCalificacion(int idPelicula, int nuevaCalificacion)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["UAIStreamingConnStr"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Pelicula SET CALIFICACION = @NuevaCalificacion WHERE ID_PELICULA = @IdPelicula";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NuevaCalificacion", nuevaCalificacion);
                        command.Parameters.AddWithValue("@IdPelicula", idPelicula);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public Pelicula GetById(int idPelicula)
        {
            try
            {
                Pelicula pelicula = null;

                string connectionString = ConfigurationManager.ConnectionStrings["UAIStreamingConnStr"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT p.*, c.DESCRIPCION as CATEGORIA_DESC
                                     FROM Pelicula p
                                     INNER JOIN CATEGORIA c ON p.ID_CATEGORIA = c.ID_CATEGORIA
                                     WHERE p.ID_PELICULA = @IdPelicula";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IdPelicula", idPelicula);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                pelicula = new Pelicula
                                {
                                    IdPelicula = Convert.ToInt32(reader["ID_PELICULA"]),
                                    IdCategoria = Convert.ToInt32(reader["ID_CATEGORIA"]),
                                    Titulo = reader["TITULO"].ToString(),
                                    Descripcion = reader["DESCRIPCION"].ToString(),
                                    AnioLanzamiento = Convert.ToInt32(reader["ANIO_LANZAMIENTO"]),
                                    Duracion = Convert.ToDecimal(reader["DURACION"]),
                                    Calificacion = Convert.ToInt32(reader["CALIFICACION"]),
                                    FechaAlta = Convert.ToDateTime(reader["FECHA_ALTA"]),
                                    CategoriaDescripcion = reader["CATEGORIA_DESC"].ToString()
                                };
                            }
                        }
                    }
                }
                return pelicula;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
