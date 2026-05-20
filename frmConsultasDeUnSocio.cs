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
    public partial class frmConsultasDeUnSocio : Form
    {
        public frmConsultasDeUnSocio()
        {
            InitializeComponent();
        }

        clsSocio socioMetodos = new clsSocio();
        private void LimpiarLabels()
        {
            lblMostrarDni.Text = "-";
            lblMostrarDomicilio.Text = "-";
            lblMostrarBarrio.Text = "-";
            lblMostrarActividad.Text = "-";
            lblMostrarDeuda.Text = "-";
        }


        private void cmbNombreSocio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNombreSocio.Text != "")
            {
                btnMostrarSocio.Enabled = true;
            }
            else
            {
                btnMostrarSocio.Enabled = false;
                LimpiarLabels();
            }
        }


        private void frmConsultasDeUnSocio_Load(object sender, EventArgs e)
        {
            // Cargar nombres de socios en el combo
            // Necesita un método CargarNombres en clsSocio similar al de clsCliente
            socioMetodos.CargarNombres(cmbNombreSocio);

            btnMostrarSocio.Enabled = false;
            LimpiarLabels();
        }

        private void btnMostrarSocio_Click(object sender, EventArgs e)
        {
            if (cmbNombreSocio.SelectedItem == null || string.IsNullOrWhiteSpace(cmbNombreSocio.Text))
            {
                MessageBox.Show("Seleccione un nombre de socio.");
                return;
            }

            string nombreBuscado = cmbNombreSocio.Text.Trim();

            clsSocio met = new clsSocio();
            bool ok = met.ConsultarPorNombre(nombreBuscado); // Igual que en clsCliente, pero adaptado a Socio

            if (ok)
            {
                // Mostrar DNI
                lblMostrarDni.Text = met.IdSocio.ToString();

                // Mostrar domicilio
                lblMostrarDomicilio.Text = met.Direccion;

                // Buscar nombres de barrio y actividad
                clsBarrio bar = new clsBarrio();
                clsActividad act = new clsActividad();

                string nomBarrio = bar.BuscarBarrio(met.IdBarrio);
                string nomActividad = act.BuscarActividad(met.IdActividad);

                lblMostrarBarrio.Text = nomBarrio;
                lblMostrarActividad.Text = nomActividad;

                // Mostrar deuda formateada
                lblMostrarDeuda.Text = met.Deuda.ToString("C2");
            }
            else
            {
                LimpiarLabels();
                MessageBox.Show("Socio no encontrado.");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
