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
    public partial class frmListadoTodosLosSocios : Form
    {
        public frmListadoTodosLosSocios()
        {
            InitializeComponent();
        }

        private void frmListadoTodosLosSocios_Load(object sender, EventArgs e)
        {
            if (dgvSocios.Columns["colDireccion"] != null)
                dgvSocios.Columns["colDireccion"].Visible = false;
            if (dgvSocios.Columns["colBarrio"] != null)
                dgvSocios.Columns["colBarrio"].Visible = false;
            if (dgvSocios.Columns["colActividad"] != null)
                dgvSocios.Columns["colActividad"].Visible = false;
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            clsSocio socio = new clsSocio();
            socio.ListarSociosCompleto(dgvSocios);

            // Calcular mayor, menor, total y promedio usando la grilla
            decimal total = 0;
            decimal mayor = 0;
            decimal menor = 0;
            int cant = 0;

            foreach (DataGridViewRow fila in dgvSocios.Rows)
            {
                if (fila.IsNewRow) continue;

                object celda = fila.Cells["colDeuda"].Value;
                if (celda == null || string.IsNullOrWhiteSpace(celda.ToString())) continue;

                // Eliminar símbolos como $ y convertir con TryParse
                string textoLimpio = celda.ToString().Replace("$", "").Trim();
                if (Decimal.TryParse(textoLimpio, out decimal d))
                {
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
            dlg.Title = "Guardar listado de socios";
            dlg.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
            dlg.AddExtension = true;
            dlg.RestoreDirectory = true;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(dlg.FileName, false, Encoding.UTF8))
                    {
                        sw.WriteLine("DNI;Nombre;Deuda");

                        foreach (DataGridViewRow fila in dgvSocios.Rows)
                        {
                            if (fila.IsNewRow) continue;

                            string dni = fila.Cells["colDNI"].Value?.ToString() ?? "";
                            string nom = fila.Cells["colNombre"].Value?.ToString() ?? "";
                            string deudaStr = fila.Cells["colDeuda"].Value?.ToString() ?? "0";

                            if (!decimal.TryParse(deudaStr, out decimal deuda))
                                deuda = 0;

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
            Font fTitulo = new Font("Arial", 18, FontStyle.Bold);
            Font fSub = new Font("Arial", 10, FontStyle.Italic);
            Font fEnc = new Font("Arial", 10, FontStyle.Bold);
            Font fTxt = new Font("Arial", 9, FontStyle.Regular);

            int margenIzq = e.MarginBounds.Left;
            int margenSup = e.MarginBounds.Top;
            int anchoUtil = e.MarginBounds.Width;

            float y = margenSup;

            e.Graphics.DrawString("Listado de todos los socios", fTitulo, Brushes.DarkBlue, margenIzq, y);
            y += 25;
            e.Graphics.DrawString("Fecha: " + DateTime.Now.ToShortDateString(), fSub, Brushes.Black, margenIzq, y);
            y += 20;

            e.Graphics.DrawLine(Pens.Black, margenIzq, y, margenIzq + anchoUtil, y);
            y += 10;

            int colDniX = margenIzq;
            int colNombreX = margenIzq + 100;
            int colDeudaX = margenIzq + 400;

            e.Graphics.DrawString("DNI", fEnc, Brushes.Black, colDniX, y);
            e.Graphics.DrawString("Nombre", fEnc, Brushes.Black, colNombreX, y);
            e.Graphics.DrawString("Deuda", fEnc, Brushes.Black, colDeudaX, y);
            y += 20;

            foreach (DataGridViewRow fila in dgvSocios.Rows)
            {
                if (fila.IsNewRow) continue;

                string dni = fila.Cells["colDNI"].Value?.ToString() ?? "";
                string nom = fila.Cells["colNombre"].Value?.ToString() ?? "";
                string deudaStr = fila.Cells["colDeuda"].Value?.ToString() ?? "0";

                if (!decimal.TryParse(deudaStr, out decimal deuda)) deuda = 0;

                e.Graphics.DrawString(dni, fTxt, Brushes.Black, colDniX, y);
                e.Graphics.DrawString(nom, fTxt, Brushes.Black, colNombreX, y);
                e.Graphics.DrawString(deuda.ToString("C2"), fTxt, Brushes.Black, colDeudaX, y);

                y += 18;
            }

            e.HasMorePages = false;
        }
    }
}
