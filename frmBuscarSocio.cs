using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGimnasioFinal
{
    public partial class frmBuscarSocio : Form
    {
        public frmBuscarSocio()
        {
            InitializeComponent();
        }

        private void Limpiar()
        {
            txtIdSocio.Text = "";
            txtMostrarNombre.Text = "";
            txtMostrarDireccion.Text = "";
            txtMostrarDeuda.Text = "";
            cmbBarrio.SelectedIndex = -1;
            cmbActividad.SelectedIndex = -1;

            // Campos solo lectura
            txtMostrarNombre.ReadOnly = true;
            txtMostrarDireccion.ReadOnly = true;
            txtMostrarDeuda.ReadOnly = true;
            cmbBarrio.Enabled = false;
            cmbActividad.Enabled = false;

            // Botones
            btnModificar.Enabled = false;
            btnGuardar.Enabled = false;
            btnEliminar.Enabled = false;
        }
        private void frmBuscarSocio_Load(object sender, EventArgs e)
        {

            clsBarrio bar = new clsBarrio();
            bar.CargarBarrios(cmbBarrio);

            clsActividad act = new clsActividad();
            act.CargarActividades(cmbActividad);

           
            Limpiar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtIdSocio.Text == "")
                {
                    MessageBox.Show("Ingresá un DNI / IdSocio para buscar.");
                    txtIdSocio.Focus();
                    return;
                }

                int idBuscado = Convert.ToInt32(txtIdSocio.Text);
                clsSocio socio = new clsSocio();
                socio.Buscar(idBuscado);

                if (socio.IdSocio != 0) 
                {
                    txtMostrarNombre.Text = socio.Nombre;
                    txtMostrarDireccion.Text = socio.Direccion;
                    txtMostrarDeuda.Text = socio.Deuda.ToString();

                    
                    cmbBarrio.Enabled = false;
                    cmbActividad.Enabled = false;
                    cmbBarrio.SelectedValue = socio.IdBarrio;
                    cmbActividad.SelectedValue = socio.IdActividad;

                    
                    txtMostrarNombre.ReadOnly = true;
                    txtMostrarDireccion.ReadOnly = true;
                    txtMostrarDeuda.ReadOnly = true;

                    
                    btnModificar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnGuardar.Enabled = false;
                }
                else
                {
                    Limpiar();
                    MessageBox.Show("No se encontró ningún socio con ese DNI / IdSocio.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("El DNI / IdSocio debe ser numérico.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar socio:\n" + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
           
            txtMostrarNombre.ReadOnly = false;
            txtMostrarDireccion.ReadOnly = false;
            txtMostrarDeuda.ReadOnly = false;
            cmbBarrio.Enabled = true;
            cmbActividad.Enabled = true;

            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
            
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtIdSocio.Text == "")
                {
                    MessageBox.Show("No hay socio seleccionado para guardar.");
                    return;
                }

                int id = Convert.ToInt32(txtIdSocio.Text);

                clsSocio cli = new clsSocio();
                cli.Nombre = txtMostrarNombre.Text;
                cli.Direccion = txtMostrarDireccion.Text;
                cli.IdBarrio = Convert.ToInt32(cmbBarrio.SelectedValue);
                cli.IdActividad = Convert.ToInt32(cmbActividad.SelectedValue);
                cli.Deuda = Convert.ToDecimal(txtMostrarDeuda.Text);

                cli.ModificarSocio(id);

                MessageBox.Show("Datos del socio modificados correctamente.");

              
                txtMostrarNombre.ReadOnly = true;
                txtMostrarDireccion.ReadOnly = true;
                txtMostrarDeuda.ReadOnly = true;
                cmbBarrio.Enabled = false;
                cmbActividad.Enabled = false;

                btnGuardar.Enabled = false;
                btnModificar.Enabled = true;
            }
            catch (FormatException)
            {
                MessageBox.Show("Error en el formato de deuda (o campos numéricos).");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar cambios:\n" + ex.Message);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtIdSocio.Text == "")
                {
                    MessageBox.Show("No hay socio seleccionado para eliminar.");
                    return;
                }

                int id = Convert.ToInt32(txtIdSocio.Text);

                DialogResult rta = MessageBox.Show(
                    "¿Seguro que querés eliminar este socio?",
                    "Confirmación",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Warning
                );

                if (rta == DialogResult.OK)
                {
                    clsSocio cli = new clsSocio();
                    cli.Eliminar(id);

                    MessageBox.Show("Socio eliminado correctamente.");
                    Limpiar();
                }
                else
                {
                    MessageBox.Show("Operación cancelada.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar socio:\n" + ex.Message);
            }
        }

        private void btnLimpiarCampos_Click(object sender, EventArgs e)
        {
            Limpiar();
            txtIdSocio.Focus();
        }
    }
}
