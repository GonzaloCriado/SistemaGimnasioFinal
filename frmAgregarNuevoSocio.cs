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
    public partial class frmAgregarNuevoSocio : Form
    {
        public frmAgregarNuevoSocio()
        {
            InitializeComponent();
        }

        private void ControlarCajasTexto()
        {
            if (txtIdSocio.Text != "" &&
                txtNombre.Text != "" &&
                txtDireccion.Text != "" &&
                txtDeuda.Text != "" &&
                cmbBarrio.SelectedIndex != -1 &&
                cmbActividad.SelectedIndex != -1)
            {
                btnAgregar.Enabled = true;
            }
            else
            {
                btnAgregar.Enabled = false;
            }
        }

        private void LimpiarCampos()
        {
            txtIdSocio.Text = "";
            txtNombre.Text = "";
            txtDireccion.Text = "";
            txtDeuda.Text = "";

            cmbBarrio.SelectedIndex = -1;
            cmbActividad.SelectedIndex = -1;

            btnAgregar.Enabled = false;

            txtIdSocio.Focus();
        }

        private void frmAgregarNuevoSocio_Load(object sender, EventArgs e)
        {
          
            clsBarrio bar = new clsBarrio();
            bar.CargarBarrios(cmbBarrio);

            clsActividad act = new clsActividad();
            act.CargarActividades(cmbActividad);

 
            cmbBarrio.SelectedIndex = -1;
            cmbActividad.SelectedIndex = -1;

            btnAgregar.Enabled = false;
        }

        private void txtIdSocio_TextChanged(object sender, EventArgs e)
        {
            ControlarCajasTexto();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            ControlarCajasTexto();
        }

        private void txtDireccion_TextChanged(object sender, EventArgs e)
        {
            ControlarCajasTexto();
        }

        private void cmbBarrio_SelectedIndexChanged(object sender, EventArgs e)
        {
            ControlarCajasTexto();
        }

        private void cmbActividad_SelectedIndexChanged(object sender, EventArgs e)
        {
            ControlarCajasTexto();
        }

        private void txtLimite_TextChanged(object sender, EventArgs e)
        {
            ControlarCajasTexto();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                clsSocio s = new clsSocio();

                // Cargar propiedades desde la interfaz
                s.IdSocio = Convert.ToInt32(txtIdSocio.Text);
                s.Nombre = txtNombre.Text;
                s.Direccion = txtDireccion.Text;
                s.IdBarrio = Convert.ToInt32(cmbBarrio.SelectedValue);
                s.IdActividad = Convert.ToInt32(cmbActividad.SelectedValue);
                s.Deuda = Convert.ToDecimal(txtDeuda.Text);

                // Alta con SQL (como en tu clsCliente.AgregarNuevoCliente)
                s.AgregarNuevoSocio();

                MessageBox.Show("Socio agregado correctamente");

                // Limpiar controles
                txtIdSocio.Text = "";
                txtNombre.Text = "";
                txtDireccion.Text = "";
                txtDeuda.Text = "";
                cmbBarrio.SelectedIndex = -1;
                cmbActividad.SelectedIndex = -1;

                btnAgregar.Enabled = false;
            }
            catch (FormatException)
            {
                MessageBox.Show("Error en el formato numérico (DNI o Deuda).\nVerificá los datos ingresados.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar socio:\n" + ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult rta = MessageBox.Show(
            "¿Desea limpiar todos los campos?",
            "Confirmación",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Question
            );

            if (rta == DialogResult.OK)
            {
                LimpiarCampos();
            }
        }
    }
}
