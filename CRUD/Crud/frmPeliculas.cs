using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelos;

namespace Crud
{
    public partial class frmPeliculas : Form
    {
        public frmPeliculas()
        {
            InitializeComponent();
        }

        private void frmPeliculas_Load(object sender, EventArgs e)
        {
            MostrarPeliculas();
        }

        private void MostrarPeliculas()
        {
            dgvPeliculas.DataSource = null;
            dgvPeliculas.DataSource = Peliculas.CargarPeliculas();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Peliculas p = new Peliculas();
            p.Nombre =txtNombre.Text;
            p.FechaLanzamiento =dtpFecha.Value;
            p.Director =txtDirector.Text;
            p.InsertarPeliculas();
            MostrarPeliculas();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Peliculas p = new Peliculas();
            p.Nombre = txtNombre.Text;
            p.FechaLanzamiento = dtpFecha.Value;
            p.Director = txtDirector.Text;
            p.Id = int.Parse(dgvPeliculas.CurrentRow.Cells[0].Value.ToString());
            if (p.EditarPeliculas() == true)
            {
                MessageBox.Show("Pelicula Actualizada Correctamente");
                MostrarPeliculas();
            }
            else
            {
                MessageBox.Show("Error al Actualizar la Pelicula");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Peliculas p = new Peliculas();
            p.Id = int.Parse(dgvPeliculas.CurrentRow.Cells[0].Value.ToString());
            if (p.EliminarPeliculas() == true)
            {
                MessageBox.Show("Pelicula Eliminada Correctamente");
                MostrarPeliculas();
            }
            else
            {
                MessageBox.Show("Error al Eliminar la Pelicula");
            }
        }
    }
}
