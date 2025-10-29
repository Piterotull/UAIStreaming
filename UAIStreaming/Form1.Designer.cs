namespace UAIStreaming
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            s = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            txtTitulo = new TextBox();
            txtDescripcion = new TextBox();
            txtAñoLanzamiento = new TextBox();
            txtDuracion = new TextBox();
            txtCalificacion = new TextBox();
            btnAltaPelicula = new Button();
            txtIDEliminar = new TextBox();
            txtIDModificacion = new TextBox();
            btnEliminarPelicula = new Button();
            btnModificarPelicula = new Button();
            dgvPeliculas = new DataGridView();
            cmbCategoria = new ComboBox();
            txtNuevaCalificacion = new TextBox();
            label5 = new Label();
            button1 = new Button();
            button2 = new Button();
            label14 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPeliculas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 12);
            label1.Name = "label1";
            label1.Size = new Size(257, 50);
            label1.TabIndex = 0;
            label1.Text = "UAI Streaming";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 77);
            label2.Name = "label2";
            label2.Size = new Size(195, 41);
            label2.TabIndex = 1;
            label2.Text = "Crear Pelicula";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 127);
            label3.Name = "label3";
            label3.Size = new Size(47, 20);
            label3.TabIndex = 2;
            label3.Text = "Titulo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 215);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 3;
            label4.Text = "Categoria";
            // 
            // s
            // 
            s.AutoSize = true;
            s.Location = new Point(14, 296);
            s.Name = "s";
            s.Size = new Size(87, 20);
            s.TabIndex = 4;
            s.Text = "Descripcion";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 367);
            label6.Name = "label6";
            label6.Size = new Size(125, 20);
            label6.TabIndex = 5;
            label6.Text = "Año Lanzamiento";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 425);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 6;
            label7.Text = "Duracion";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(14, 507);
            label8.Name = "label8";
            label8.Size = new Size(86, 20);
            label8.TabIndex = 7;
            label8.Text = "Calificacion";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(343, 552);
            label10.Name = "label10";
            label10.Size = new Size(229, 41);
            label10.TabIndex = 9;
            label10.Text = "Eliminar Pelicula";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(675, 552);
            label11.Name = "label11";
            label11.Size = new Size(300, 41);
            label11.TabIndex = 10;
            label11.Text = "Modificar Calificacion";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(343, 617);
            label12.Name = "label12";
            label12.Size = new Size(78, 20);
            label12.TabIndex = 11;
            label12.Text = "ID Pelicula";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(675, 594);
            label13.Name = "label13";
            label13.Size = new Size(78, 20);
            label13.TabIndex = 12;
            label13.Text = "ID Pelicula";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(14, 163);
            txtTitulo.Margin = new Padding(3, 4, 3, 4);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(228, 27);
            txtTitulo.TabIndex = 13;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(14, 332);
            txtDescripcion.Margin = new Padding(3, 4, 3, 4);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(228, 27);
            txtDescripcion.TabIndex = 14;
            // 
            // txtAñoLanzamiento
            // 
            txtAñoLanzamiento.Location = new Point(14, 391);
            txtAñoLanzamiento.Margin = new Padding(3, 4, 3, 4);
            txtAñoLanzamiento.Name = "txtAñoLanzamiento";
            txtAñoLanzamiento.Size = new Size(228, 27);
            txtAñoLanzamiento.TabIndex = 15;
            // 
            // txtDuracion
            // 
            txtDuracion.Location = new Point(14, 449);
            txtDuracion.Margin = new Padding(3, 4, 3, 4);
            txtDuracion.Name = "txtDuracion";
            txtDuracion.Size = new Size(228, 27);
            txtDuracion.TabIndex = 16;
            // 
            // txtCalificacion
            // 
            txtCalificacion.Location = new Point(14, 531);
            txtCalificacion.Margin = new Padding(3, 4, 3, 4);
            txtCalificacion.Name = "txtCalificacion";
            txtCalificacion.Size = new Size(228, 27);
            txtCalificacion.TabIndex = 17;
            // 
            // btnAltaPelicula
            // 
            btnAltaPelicula.Location = new Point(14, 584);
            btnAltaPelicula.Margin = new Padding(3, 4, 3, 4);
            btnAltaPelicula.Name = "btnAltaPelicula";
            btnAltaPelicula.Size = new Size(229, 52);
            btnAltaPelicula.TabIndex = 19;
            btnAltaPelicula.Text = "Alta Pelicula";
            btnAltaPelicula.UseVisualStyleBackColor = true;
            btnAltaPelicula.Click += btnAltaPelicula_Click_1;
            // 
            // txtIDEliminar
            // 
            txtIDEliminar.Location = new Point(343, 641);
            txtIDEliminar.Margin = new Padding(3, 4, 3, 4);
            txtIDEliminar.Name = "txtIDEliminar";
            txtIDEliminar.Size = new Size(228, 27);
            txtIDEliminar.TabIndex = 20;
            // 
            // txtIDModificacion
            // 
            txtIDModificacion.Location = new Point(675, 618);
            txtIDModificacion.Margin = new Padding(3, 4, 3, 4);
            txtIDModificacion.Name = "txtIDModificacion";
            txtIDModificacion.Size = new Size(228, 27);
            txtIDModificacion.TabIndex = 21;
            // 
            // btnEliminarPelicula
            // 
            btnEliminarPelicula.Location = new Point(343, 680);
            btnEliminarPelicula.Margin = new Padding(3, 4, 3, 4);
            btnEliminarPelicula.Name = "btnEliminarPelicula";
            btnEliminarPelicula.Size = new Size(229, 52);
            btnEliminarPelicula.TabIndex = 22;
            btnEliminarPelicula.Text = "Eliminar Pelicula";
            btnEliminarPelicula.UseVisualStyleBackColor = true;
            btnEliminarPelicula.Click += btnEliminarPelicula_Click_1;
            // 
            // btnModificarPelicula
            // 
            btnModificarPelicula.Location = new Point(675, 722);
            btnModificarPelicula.Margin = new Padding(3, 4, 3, 4);
            btnModificarPelicula.Name = "btnModificarPelicula";
            btnModificarPelicula.Size = new Size(229, 52);
            btnModificarPelicula.TabIndex = 23;
            btnModificarPelicula.Text = "Modificar Calificacion";
            btnModificarPelicula.UseVisualStyleBackColor = true;
            btnModificarPelicula.Click += btnModificarPelicula_Click;
            // 
            // dgvPeliculas
            // 
            dgvPeliculas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeliculas.Location = new Point(267, 23);
            dgvPeliculas.Margin = new Padding(3, 4, 3, 4);
            dgvPeliculas.Name = "dgvPeliculas";
            dgvPeliculas.RowHeadersWidth = 51;
            dgvPeliculas.Size = new Size(738, 504);
            dgvPeliculas.TabIndex = 24;
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(14, 248);
            cmbCategoria.Margin = new Padding(3, 4, 3, 4);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(228, 28);
            cmbCategoria.TabIndex = 25;
            // 
            // txtNuevaCalificacion
            // 
            txtNuevaCalificacion.Location = new Point(675, 684);
            txtNuevaCalificacion.Margin = new Padding(3, 4, 3, 4);
            txtNuevaCalificacion.Name = "txtNuevaCalificacion";
            txtNuevaCalificacion.Size = new Size(228, 27);
            txtNuevaCalificacion.TabIndex = 26;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(675, 660);
            label5.Name = "label5";
            label5.Size = new Size(132, 20);
            label5.TabIndex = 27;
            label5.Text = "Nueva Calificacion";
            // 
            // button1
            // 
            button1.Location = new Point(15, 724);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(229, 32);
            button1.TabIndex = 28;
            button1.Text = "Agregar al borrador";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(15, 764);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(229, 52);
            button2.TabIndex = 29;
            button2.Text = "Confirmar Cambios";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(15, 679);
            label14.Name = "label14";
            label14.Size = new Size(194, 41);
            label14.TabIndex = 30;
            label14.Text = "Carga Masiva";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1031, 871);
            Controls.Add(label14);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(txtNuevaCalificacion);
            Controls.Add(cmbCategoria);
            Controls.Add(dgvPeliculas);
            Controls.Add(btnModificarPelicula);
            Controls.Add(btnEliminarPelicula);
            Controls.Add(txtIDModificacion);
            Controls.Add(txtIDEliminar);
            Controls.Add(btnAltaPelicula);
            Controls.Add(txtCalificacion);
            Controls.Add(txtDuracion);
            Controls.Add(txtAñoLanzamiento);
            Controls.Add(txtDescripcion);
            Controls.Add(txtTitulo);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(s);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "UAIStreming";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPeliculas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label s;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private TextBox txtTitulo;
        private TextBox txtDescripcion;
        private TextBox txtAñoLanzamiento;
        private TextBox txtDuracion;
        private TextBox txtCalificacion;
        private Button btnAltaPelicula;
        private TextBox txtIDEliminar;
        private TextBox txtIDModificacion;
        private Button btnEliminarPelicula;
        private Button btnModificarPelicula;
        private DataGridView dgvPeliculas;
        private ComboBox cmbCategoria;
        private TextBox txtNuevaCalificacion;
        private Label label5;
        private Button button1;
        private Button button2;
        private Label label14;
    }
}
