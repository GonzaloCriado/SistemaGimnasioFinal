using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.Remoting.Messaging;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;

namespace SistemaGimnasioFinal
{
    internal class clsActividad
    {
        private OleDbConnection conexion = new OleDbConnection();
        private OleDbCommand comando = new OleDbCommand();
        private OleDbDataAdapter adaptador = new OleDbDataAdapter();

        private string CadenaConexion = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=BD_Clientes.mdb";
        private string Tabla = "Actividad";

        public string BuscarActividad(int idActividad)
        {
            string resultado = "";

            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                adaptador = new OleDbDataAdapter(comando);
                DataSet DS = new DataSet();
                adaptador.Fill(DS, Tabla);

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[Tabla].Rows)
                    {
                        if (Convert.ToInt32(fila["idActividad"]) == idActividad)
                        {
                            resultado = fila["Nombre"].ToString();
                            break;
                        }
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al buscar actividad:\n" + e.ToString());
            }

            return resultado;
        }

        public void CargarActividades(ComboBox combo)
        {
            try
            {
                combo.Items.Clear();

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText = "SELECT idActividad, Nombre FROM " + Tabla + " ORDER BY Nombre";

                adaptador = new OleDbDataAdapter(comando);
                DataSet DS = new DataSet();
                adaptador.Fill(DS);

                if (DS.Tables[0].Rows.Count > 0)
                {
                    combo.DataSource = DS.Tables[0];
                    combo.DisplayMember = "Nombre";
                    combo.ValueMember = "idActividad";
                    combo.SelectedIndex = -1;
                }

                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar actividades:\n" + ex.Message);
            }
        }
    }
}
