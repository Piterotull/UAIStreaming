using Business;
using Entities;
using System.Configuration;

namespace UAIStreaming
{
    public partial class Form1 : Form
    {

        private PeliculaBusiness peliculaBusiness = new PeliculaBusiness();
        private CategoriaBusiness categoriaBusiness = new CategoriaBusiness();

        private List<Pelicula> borradorPeliculas = new List<Pelicula>();
        public Form1()
        {
            InitializeComponent();
            CargarDatosIniciales();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatosIniciales();
        }

        private void CargarDatosIniciales()
        {
            try
            {
                var categorias = categoriaBusiness.ObtenerTodasLasCategorias();
                cmbCategoria.DataSource = categorias;
                cmbCategoria.DisplayMember = "Descripcion";
                cmbCategoria.ValueMember = "IdCategoria";

                CargarPeliculasEnDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos iniciales: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CargarPeliculasEnDataGridView()
        {
            try
            {
                var peliculas = peliculaBusiness.ObtenerTodasLasPeliculas();
                dgvPeliculas.DataSource = peliculas;
                ConfigurarDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar películas: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ConfigurarDataGridView()
        {
            if (dgvPeliculas.Columns.Count > 0)
            {
                dgvPeliculas.Columns["IdCategoria"].Visible = false;

                dgvPeliculas.Columns["IdPelicula"].HeaderText = "ID";
                dgvPeliculas.Columns["Titulo"].HeaderText = "Título";
                dgvPeliculas.Columns["Descripcion"].HeaderText = "Descripción";
                dgvPeliculas.Columns["AnioLanzamiento"].HeaderText = "Año";
                dgvPeliculas.Columns["Duracion"].HeaderText = "Duración (hs)";
                dgvPeliculas.Columns["Calificacion"].HeaderText = "Calificación";
                dgvPeliculas.Columns["FechaAlta"].HeaderText = "Fecha Alta";
                dgvPeliculas.Columns["CategoriaDescripcion"].HeaderText = "Categoría";
            }
        }
        private void LimpiarFormularioAlta()
        {
            txtTitulo.Clear();
            txtDescripcion.Clear();
            txtAñoLanzamiento.Clear();
            txtDuracion.Clear();
            txtCalificacion.Clear();
            if (cmbCategoria.Items.Count > 0)
            {
                cmbCategoria.SelectedIndex = 0;
            }
        }

        private void btnAltaPelicula_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text) ||
                    string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
                    string.IsNullOrWhiteSpace(txtAñoLanzamiento.Text) ||
                    string.IsNullOrWhiteSpace(txtDuracion.Text) ||
                    string.IsNullOrWhiteSpace(txtCalificacion.Text))
                {
                    MessageBox.Show("Todos los campos son obligatorios", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string titulo = txtTitulo.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                int idCategoria = (int)cmbCategoria.SelectedValue;

                if (!int.TryParse(txtAñoLanzamiento.Text, out int anioLanzamiento))
                {
                    MessageBox.Show("El año debe ser un número válido", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtDuracion.Text, out decimal duracion))
                {
                    MessageBox.Show("La duración debe ser un número válido (ej: 2.5)", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtCalificacion.Text, out int calificacion))
                {
                    MessageBox.Show("La calificación debe ser un número entre 0 y 5", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var nuevaPelicula = new Pelicula
                {
                    Titulo = titulo,
                    Descripcion = descripcion,
                    IdCategoria = idCategoria,
                    AnioLanzamiento = anioLanzamiento,
                    Duracion = duracion,
                    Calificacion = calificacion
                };

                peliculaBusiness.CrearPelicula(nuevaPelicula);

                MessageBox.Show("Película creada exitosamente!", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormularioAlta();
                CargarPeliculasEnDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminarPelicula_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIDEliminar.Text))
                {
                    MessageBox.Show("Ingrese un ID válido para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtIDEliminar.Text, out int idPelicula))
                {
                    MessageBox.Show("El ID debe ser un número válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show($"¿Está seguro que desea eliminar la película con ID {idPelicula}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    peliculaBusiness.EliminarPelicula(idPelicula);

                    MessageBox.Show("Película eliminada exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtIDEliminar.Clear();
                    CargarPeliculasEnDataGridView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar película: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificarPelicula_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIDModificacion.Text) ||
                    string.IsNullOrWhiteSpace(txtNuevaCalificacion.Text))
                {
                    MessageBox.Show("Ingrese el ID de la película y la nueva calificación", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtIDModificacion.Text, out int idPelicula))
                {
                    MessageBox.Show("El ID debe ser un número válido", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtNuevaCalificacion.Text, out int nuevaCalificacion))
                {
                    MessageBox.Show("La calificación debe ser un número entre 0 y 5", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                peliculaBusiness.ModificarCalificacion(idPelicula, nuevaCalificacion);

                MessageBox.Show("Calificación modificada exitosamente!", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtIDModificacion.Clear();
                txtNuevaCalificacion.Clear();
                CargarPeliculasEnDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar calificación: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Pelicula pelicula = new Pelicula
            {
                Titulo = txtTitulo.Text,
                Descripcion = txtDescripcion.Text,
                IdCategoria = Convert.ToInt32(cmbCategoria.SelectedValue),
                AnioLanzamiento = Convert.ToInt32(txtAñoLanzamiento.Text),
                Duracion = Convert.ToInt32(txtDuracion.Text),
                Calificacion = Convert.ToInt32(txtCalificacion.Text)
            };

            borradorPeliculas.Add(pelicula);

            MessageBox.Show("Película agregada al borrador. Recuerde guardar los cambios.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                peliculaBusiness.CrearMutiplesPeliculas(borradorPeliculas);
            }catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar películas en borrador: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
