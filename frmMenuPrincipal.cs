using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGimnasioFinal
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void acercaDelDesarrolladorDelSistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAcercaDesarrollador ventana = new frmAcercaDesarrollador();
            ventana.ShowDialog();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void agregarNuevosSociosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAgregarNuevoSocio ventana = new frmAgregarNuevoSocio();
            ventana.ShowDialog();
        }

        private void buscarSocioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBuscarSocio ventana = new frmBuscarSocio();
            ventana.ShowDialog();

        }

        private void consultaDeUnSocioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConsultasDeUnSocio ventana = new frmConsultasDeUnSocio();
            ventana.ShowDialog();
        }

        private void listadoDeTodosLosSociosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListadoTodosLosSocios ventana = new frmListadoTodosLosSocios();
            ventana.ShowDialog();
        }

        private void listadoDeSociosDeudoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListadoSociosDeudores ventana = new frmListadoSociosDeudores();
            ventana.ShowDialog();
        }

        private void listadoDeSociosDeUnaActividadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListadoSociosPorActividad ventana = new frmListadoSociosPorActividad();
            ventana.ShowDialog();
        }

        private void listadoDeSociosDeUnBarrioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListadoSociosPorBarrio ventana = new frmListadoSociosPorBarrio();
            ventana.ShowDialog();
        }
    }
}
