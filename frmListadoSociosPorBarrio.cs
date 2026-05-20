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
    public partial class frmListadoSociosPorBarrio : Form
    {
        public frmListadoSociosPorBarrio()
        {
            InitializeComponent();
        }

        private void frmListadoSociosPorBarrio_Load(object sender, EventArgs e)
        {
            clsBarrio bar = new clsBarrio();
            bar.CargarBarrios(cmbBarrio);
            cmbBarrio.SelectedIndex = -1;
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            if (cmbBarrio.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccioná un barrio.");
                return;
            }

            int idBar = Convert.ToInt32(cmbBarrio.SelectedValue);
            clsSocio socio = new clsSocio();
            socio.ListarPorBarrio(dgvSociosBarrio, idBar);

            decimal total = 0;
            int cant = 0;

            foreach (DataGridViewRow fila in dgvSociosBarrio.Rows)
            {
                if (fila.IsNewRow) continue;
                decimal d = Convert.ToDecimal(fila.Cells["colDeuda"].Value);
                total += d;
                cant++;
            }

            lblMostrarCantidadSocios.Text = cant.ToString();
            lblMostrarTotalDeuda.Text = total.ToString("C2");
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Title = "Guardar listado por barrio";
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
                        foreach (DataGridViewRow fila in dgvSociosBarrio.Rows)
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

            string barrioSel = (cmbBarrio.SelectedItem != null) ? cmbBarrio.Text : "";

            e.Graphics.DrawString("Socios del barrio: " + barrioSel,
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

            foreach (DataGridViewRow fila in dgvSociosBarrio.Rows)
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
