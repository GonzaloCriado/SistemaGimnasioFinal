using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGimnasioFinal
{
    internal class clsSocio
    {
        private OleDbConnection conexion = new OleDbConnection();
        private OleDbCommand comando = new OleDbCommand();
        private OleDbDataAdapter adaptador = new OleDbDataAdapter();

        private string CadenaConexion = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=BD_Clientes.mdb";
        private string Tabla = "Socio";


        private decimal deudaTotal;
        private int cantidad;

        public decimal DeudaTotal { get { return deudaTotal; } }
        public int Cantidad { get { return cantidad; } }
        public decimal PromedioDeuda
        {
            get
            {
                if (cantidad == 0) return 0;
                return deudaTotal / cantidad;
            }
        }

        private int idSoc;
        private string nom;
        private string dir;
        private int idBarrio;
        private int idActividad;
        private decimal deu;

        public int IdSocio
        {
            get { return idSoc; }
            set { idSoc = value; }
        }

        public string Nombre
        {
            get { return nom; }
            set { nom = value; }
        }

        public string Direccion
        {
            get { return dir; }
            set { dir = value; }
        }

        public int IdBarrio
        {
            get { return idBarrio; }
            set { idBarrio = value; }
        }

        public int IdActividad
        {
            get { return idActividad; }
            set { idActividad = value; }
        }

        public decimal Deuda
        {
            get { return deu; }
            set { deu = value; }
        }

       
        public void Listar(DataGridView grilla)
        {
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

                grilla.DataSource = DS.Tables[Tabla];

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar socios:\n" + e.ToString());
            }
        }

     
        public void ListarSociosCompleto(DataGridView grilla)
        {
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

                grilla.Rows.Clear();
                deudaTotal = 0;
                cantidad = 0;

                clsBarrio bar = new clsBarrio();
                clsActividad act = new clsActividad();

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[Tabla].Rows)
                    {
                        int idS = Convert.ToInt32(fila["IdSocio"]);
                        string nombre = fila["Nombre"].ToString();
                        decimal d = Convert.ToDecimal(fila["Deuda"]);

                        grilla.Rows.Add(idS, nombre, d);

                        deudaTotal += d;
                        cantidad++;
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar socios completos:\n" + e.ToString());
            }
        }

        
        public void AgregarNuevoSocio()
        {
            try
            {
                string sql = "";
                sql = "INSERT INTO Socio (IdSocio,Nombre,Direccion,idBarrio,idActividad,Deuda) ";
                sql += "VALUES (" + idSoc.ToString() + ",'" + nom + "','" + dir.Replace("'", "''") + "',";
                sql += idBarrio.ToString() + "," + idActividad.ToString() + "," + deu.ToString().Replace(',', '.') + ")";

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText = sql;
                comando.ExecuteNonQuery();

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al agregar socio:\n" + e.ToString());
            }
        }


        public void Buscar(int idBuscado)
        {
            try
            {
                idSoc = 0;
                nom = "";
                dir = "";
                idBarrio = 0;
                idActividad = 0;
                deu = 0;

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
                        if (Convert.ToInt32(fila["IdSocio"]) == idBuscado)
                        {
                            idSoc = Convert.ToInt32(fila["IdSocio"]);
                            nom = fila["Nombre"].ToString();
                            dir = fila["Direccion"].ToString();
                            idBarrio = Convert.ToInt32(fila["idBarrio"]);
                            idActividad = Convert.ToInt32(fila["idActividad"]);
                            deu = Convert.ToDecimal(fila["Deuda"]);
                            break;
                        }
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al buscar socio:\n" + e.ToString());
            }
        }
        public void ModificarSocio(int idSocio)
        {
            try
            {
                
                string nombreLimpio = nom.Replace("'", "''");
                string direccionLimpia = dir.Replace("'", "''");
                string deudaTexto = deu.ToString().Replace(',', '.');

                string sql = "";
                sql = "UPDATE Socio SET ";
                sql += "Nombre = '" + nombreLimpio + "', ";
                sql += "Direccion = '" + direccionLimpia + "', ";
                sql += "idBarrio = " + idBarrio.ToString() + ", ";
                sql += "idActividad = " + idActividad.ToString() + ", ";
                sql += "Deuda = " + deudaTexto;
                sql += " WHERE IdSocio = " + idSocio.ToString();

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText = sql;
                comando.ExecuteNonQuery();

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al modificar socio:\n" + e.ToString());
            }
        }

        public void Eliminar(int idSocio)
        {
            try
            {
                string sql = "DELETE * FROM Socio WHERE IdSocio = " + idSocio.ToString();

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText = sql;
                comando.ExecuteNonQuery();

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al eliminar socio:\n" + e.ToString());
            }
        }

        
        public void ModificarDeuda(int idSocio, decimal nuevaDeuda)
        {
            try
            {
                string sql = "UPDATE Socio SET Deuda = " + nuevaDeuda.ToString().Replace(',', '.') +
                             " WHERE IdSocio = " + idSocio.ToString();

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText = sql;
                comando.ExecuteNonQuery();

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al modificar socio:\n" + e.ToString());
            }
        }

        public void CargarNombres(ComboBox combo)
        {
            try
            {
                combo.Items.Clear();

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText = "SELECT Nombre FROM " + Tabla + " ORDER BY Nombre";

                adaptador = new OleDbDataAdapter(comando);
                DataSet DS = new DataSet();
                adaptador.Fill(DS);

                if (DS.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[0].Rows)
                    {
                        if (!fila.IsNull("Nombre"))
                            combo.Items.Add(fila["Nombre"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar nombres de socios:\n" + ex.Message);
            }
            finally
            {
                if (conexion.State != ConnectionState.Closed) conexion.Close();
                if (combo.Items.Count > 0) combo.SelectedIndex = 0;
            }
        }

        public bool ConsultarPorNombre(string nombreBuscado)
        {
            bool ok = false;
            idSoc = 0; nom = ""; dir = ""; idBarrio = 0; idActividad = 0; deu = 0;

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
                        string nombre = fila.IsNull("Nombre") ? "" : fila["Nombre"].ToString();

                        if (string.Equals(nombre.Trim(), nombreBuscado.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            idSoc = Convert.ToInt32(fila["IdSocio"]);
                            nom = nombre;
                            dir = fila.IsNull("Direccion") ? "" : fila["Direccion"].ToString();
                            idBarrio = fila.IsNull("idBarrio") ? 0 : Convert.ToInt32(fila["idBarrio"]);
                            idActividad = fila.IsNull("idActividad") ? 0 : Convert.ToInt32(fila["idActividad"]);
                            deu = fila.IsNull("Deuda") ? 0 : Convert.ToDecimal(fila["Deuda"]);

                            ok = true;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar socio por nombre:\n" + ex.Message);
            }
            finally
            {
                if (conexion.State != ConnectionState.Closed)
                    conexion.Close();
            }

            return ok;
        }


        public void ListarDeudores(DataGridView grilla)
        {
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

                grilla.Rows.Clear();
                deudaTotal = 0;
                cantidad = 0;

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[Tabla].Rows)
                    {
                        decimal d = Convert.ToDecimal(fila["Deuda"]);
                        if (d > 0)
                        {
                            grilla.Rows.Add(
                                Convert.ToInt32(fila["IdSocio"]),
                                fila["Nombre"].ToString(),
                                d
                            );
                            deudaTotal += d;
                            cantidad++;
                        }
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar deudores:\n" + e.ToString());
            }
        }


        public void ListarPorActividad(DataGridView grilla, int idAct)
        {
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

                grilla.Rows.Clear();
                deudaTotal = 0;
                cantidad = 0;

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[Tabla].Rows)
                    {
                        if (Convert.ToInt32(fila["idActividad"]) == idAct)
                        {
                            int idS = Convert.ToInt32(fila["IdSocio"]);
                            string nombre = fila["Nombre"].ToString();
                            decimal d = Convert.ToDecimal(fila["Deuda"]);

                            grilla.Rows.Add(idS, nombre, d);

                            deudaTotal += d;
                            cantidad++;
                        }
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar socios por actividad:\n" + e.ToString());
            }
        }


        public void ListarPorBarrio(DataGridView grilla, int idBar)
        {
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

                grilla.Rows.Clear();
                deudaTotal = 0;
                cantidad = 0;

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[Tabla].Rows)
                    {
                        if (Convert.ToInt32(fila["idBarrio"]) == idBar)
                        {
                            int idS = Convert.ToInt32(fila["IdSocio"]);
                            string nombre = fila["Nombre"].ToString();
                            decimal d = Convert.ToDecimal(fila["Deuda"]);

                            grilla.Rows.Add(idS, nombre, d);

                            deudaTotal += d;
                            cantidad++;
                        }
                    }
                }

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al listar socios por barrio:\n" + e.ToString());
            }
        }

        
        public void ExportarSocios(string nombreArchivo)
        {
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

                StreamWriter AD = new StreamWriter(nombreArchivo, false, Encoding.UTF8);
                AD.WriteLine("IdSocio;Nombre;Direccion;idBarrio;idActividad;Deuda");

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[Tabla].Rows)
                    {
                        AD.Write(fila["IdSocio"].ToString()); AD.Write(";");
                        AD.Write(fila["Nombre"].ToString()); AD.Write(";");
                        AD.Write(fila["Direccion"].ToString()); AD.Write(";");
                        AD.Write(fila["idBarrio"].ToString()); AD.Write(";");
                        AD.Write(fila["idActividad"].ToString()); AD.Write(";");
                        AD.WriteLine(Convert.ToDecimal(fila["Deuda"]));
                    }
                }

                AD.Close();
                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al exportar socios:\n" + e.ToString());
            }
        }
    }
}
