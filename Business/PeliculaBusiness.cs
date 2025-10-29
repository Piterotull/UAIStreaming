using DAL;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Business
{
    public class PeliculaBusiness
    {
        private PeliculaDAL peliculaDAL = new PeliculaDAL();
        private CategoriaDAL categoriaDAL = new CategoriaDAL();

        public List<Pelicula> ObtenerTodasLasPeliculas()
        {
            try
            {
                return peliculaDAL.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener las películas: " + ex.Message);
            }
        }

        public void CrearPelicula(Pelicula pelicula)
        {
            if (pelicula == null)
                throw new ArgumentNullException(nameof(pelicula), "La película no puede ser nula.");

            try
            {
                using (var trx = new TransactionScope())
                {
                    ValidarTitulo(pelicula.Titulo);
                    ValidarDescripcion(pelicula.Descripcion);
                    ValidarCategoria(pelicula.IdCategoria);
                    ValidarAnioLanzamiento(pelicula.AnioLanzamiento);
                    ValidarDuracion(pelicula.Duracion);
                    ValidarCalificacion(pelicula.Calificacion);
                    pelicula.FechaAlta = DateTime.Now;

                    peliculaDAL.GuardarPelicula(pelicula);
                    trx.Complete();
                }
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CrearMutiplesPeliculas(List<Pelicula> peliculas)
        {
            try
            {
                if (peliculas == null || peliculas.Count == 0)
                    throw new ArgumentException("La lista de películas no puede estar vacía.");

                using (var trx = new TransactionScope())
                {
                    foreach (var pelicula in peliculas)
                    {
                        CrearPelicula(pelicula);
                    }
                    trx.Complete();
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
                using (var trx = new TransactionScope())
                {
                    if (idPelicula <= 0)
                        throw new ArgumentException("ID de película inválido");

                    var pelicula = peliculaDAL.GetById(idPelicula);
                    if (pelicula == null)
                        throw new ArgumentException("La película no existe");

                    peliculaDAL.EliminarPelicula(idPelicula);
                    trx.Complete();
                }
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar película: " + ex.Message);
            }
        }

        public void ModificarCalificacion(int idPelicula, int nuevaCalificacion)
        {
            try
            {
                using (var trx = new TransactionScope())
                {
                    if (idPelicula <= 0)
                        throw new ArgumentException("ID de película inválido");

                    ValidarCalificacion(nuevaCalificacion);

                    var pelicula = peliculaDAL.GetById(idPelicula);
                    if (pelicula == null)
                        throw new ArgumentException("La película no existe");

                    peliculaDAL.ActualizarCalificacion(idPelicula, nuevaCalificacion);
                    trx.Complete();
                }
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar calificación: " + ex.Message);
            }
        }

        // Métodos de validación según el enunciado
        private void ValidarTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título no puede estar vacío");

            if (titulo.Trim().Length <= 5)
                throw new ArgumentException("El título debe tener más de 5 caracteres");
        }

        private void ValidarDescripcion(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción no puede estar vacía");

            if (descripcion.Trim().Length <= 15)
                throw new ArgumentException("La descripción debe tener más de 15 caracteres");
        }

        private void ValidarCategoria(int idCategoria)
        {
            if (idCategoria <= 0)
                throw new ArgumentException("La categoría no puede estar vacía");

            var categoria = categoriaDAL.GetById(idCategoria);
            if (categoria == null)
                throw new ArgumentException("La categoría seleccionada no existe");
        }

        private void ValidarAnioLanzamiento(int anioLanzamiento)
        {
            int anioActual = DateTime.Now.Year;

            if (anioLanzamiento < 1970)
                throw new ArgumentException("El año de lanzamiento no puede ser menor a 1970");

            if (anioLanzamiento > anioActual)
                throw new ArgumentException($"El año de lanzamiento no puede ser mayor al año actual ({anioActual})");
        }

        private void ValidarDuracion(decimal duracion)
        {
            if (duracion < 1.0m)
                throw new ArgumentException("La duración no puede ser menor a 1 hora");

            if (duracion > 4.0m)
                throw new ArgumentException("La duración no puede ser mayor a 4 horas");
        }

        private void ValidarCalificacion(int calificacion)
        {
            if (calificacion < 0 || calificacion > 5)
                throw new ArgumentException("La calificación debe ser un valor entre 0 y 5");

            if (calificacion != 0 && calificacion != 1 && calificacion != 2 &&
                calificacion != 3 && calificacion != 4 && calificacion != 5)
                throw new ArgumentException("La calificación debe ser: 0, 1, 2, 3, 4 o 5");
        }

        public Pelicula ObtenerPeliculaPorId(int idPelicula)
        {
            try
            {
                if (idPelicula <= 0)
                    throw new ArgumentException("ID de película inválido");

                return peliculaDAL.GetById(idPelicula);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener película: " + ex.Message);
            }
        }
    }
}
