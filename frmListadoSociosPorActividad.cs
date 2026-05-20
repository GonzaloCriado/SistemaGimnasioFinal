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
    public partial class frmListadoSociosPorActividad : Form
    {
        public frmListadoSociosPorActividad()
        {
            InitializeComponent();
        }

        private void frmListadoSociosPorActividad_Load(object sender, EventArgs e)
        {
            clsActividad act = new clsActividad();
            act.CargarActividades(cmbActividad);
            cmbActividad.SelectedIndex = -1;
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            if (cmbActividad.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccioná una actividad.");
                return;
            }

            int idAct = Convert.ToInt32(cmbActividad.SelectedValue);
            clsSocio socio = new clsSocio();
            socio.ListarPorActividad(dgvSociosActividad, idAct);

            decimal total = 0;
            decimal mayor = 0;
            decimal menor = 0;
            int cant = 0;

            foreach (DataGridViewRow fila in dgvSociosActividad.Rows)
            {
                if (fila.IsNewRow) continue;
                decimal d = Convert.ToDecimal(fila.Cells["colDeuda"].Value);

                if (cant == 0)
                {
                    mayor = d;
                    menor = d;
                }
                else
                {
                    if (d > mayor) mayor = d;
                    if (d < menor) menor = d;
                }

                total += d;
                cant++;
            }

            decimal promedio = 0;
            if (cant > 0) promedio = total / cant;

            lblMostrarMayorDeuda.Text = mayor.ToString("C2");
            lblMostrarMenorDeuda.Text = menor.ToString("C2");
            lblMostrarPromedioDeuda.Text = promedio.ToString("C2");
            lblMostrarTotalDeuda.Text = total.ToString("C2");
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Title = "Guardar listado por actividad";
            dlg.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
            dlg.AddExtension = true;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (System.IO.StreamWriter sw =
                           new System.IO.StreamWriter(dlg.FileName, false, Encoding.UTF8))
                    {
                        sw.WriteLine("DNI;Nombre;Deuda");
                        foreach (DataGridViewRow fila in dgvSociosActividad.Rows)
                        {
                            if (fila.IsNewRow) continue;
                            string dni = fila.Cells["colDni"].Value.ToString();
                            string nom = fila.Cells["colNombre"].Value.ToString();
                            decimal deuda = Convert.ToDecimal(fila.Cells["colDeuda"].Value);

                            sw.Write(dni); sw.Write(";");
                            sw.Write(nom); sw.Write(";");
                            sw.WriteLine(deuda.ToString().Replace(',', '.'));
                        }
                    }
                    MessageBox.Show("Reporte exportado correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar:\n" + ex.Message);
                }
            }
        }

        private void btnImprimirReporte_Click(object sender, EventArgs e)
        {
            if (prtImprimir.ShowDialog() == DialogResult.OK)
            {
                prtDocumento.PrinterSettings = prtImprimir.PrinterSettings;
                prtDocumento.Print();
            }
        }

        private void prtDocumento_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font fTitulo = new Font("Arial", 16, FontStyle.Bold);
            Font fEnc = new Font("Arial", 10, FontStyle.Bold);
            Font fTxt = new Font("Arial", 9, FontStyle.Regular);

            int margenIzq = e.MarginBounds.Left;
            int margenSup = e.MarginBounds.Top;
            int anchoUtil = e.MarginBounds.Width;
            float y = margenSup;

            string actividadSel = (cmbActividad.SelectedItem != null)
                ? cmbActividad.Text
                : "";

            e.Graphics.DrawString("Socios por actividad: " + actividadSel,
                                  fTitulo, Brushes.DarkBlue, margenIzq, y);
            y += 25;

            e.Graphics.DrawLine(Pens.Black, margenIzq, y, margenIzq + anchoUtil, y);
            y += 10;

            int colDniX = margenIzq;
            int colNombreX = margenIzq + 100;
            int colDeudaX = margenIzq + 400;

            e.Graphics.DrawString("DNI", fEnc, Brushes.Black, colDniX, y);
            e.Graphics.DrawString("Nombre", fEnc, Brushes.Black, colNombreX, y);
            e.Graphics.DrawString("Deuda", fEnc, Brushes.Black, colDeudaX, y);
            y += 20;

            foreach (DataGridViewRow fila in dgvSociosActividad.Rows)
            {
                if (fila.IsNewRow) continue;

                string dni = fila.Cells["colDni"].Value.ToString();
                string nom = fila.Cells["colNombre"].Value.ToString();
                string deuda = Convert.ToDecimal(fila.Cells["colDeuda"].Value).ToString("C2");

                e.Graphics.DrawString(dni, fTxt, Brushes.Black, colDniX, y);
                e.Graphics.DrawString(nom, fTxt, Brushes.Black, colNombreX, y);
                e.Graphics.DrawString(deuda, fTxt, Brushes.Black, colDeudaX, y);
                y += 18;
            }

            e.HasMorePages = false;
        }
    }
}
