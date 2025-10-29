using DAL;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public class CategoriaBusiness
    {
        private CategoriaDAL categoriaDAL = new CategoriaDAL();

        public List<Categoria> ObtenerTodasLasCategorias()
        {
            try
            {
                return categoriaDAL.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener las categorías: " + ex.Message);
            }
        }

        public Categoria ObtenerCategoriaPorId(int idCategoria)
        {
            try
            {
                if (idCategoria <= 0)
                    throw new ArgumentException("ID de categoría inválido");

                return categoriaDAL.GetById(idCategoria);
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener categoría: " + ex.Message);
            }
        }
    }
}
