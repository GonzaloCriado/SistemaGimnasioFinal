namespace SistemaGimnasioFinal
{
    partial class frmListadoSociosPorActividad
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListadoSociosPorActividad));
            this.cmbActividad = new System.Windows.Forms.ComboBox();
            this.lblCiudad = new System.Windows.Forms.Label();
            this.grpListarClientes = new System.Windows.Forms.GroupBox();
            this.lblMostrarTotalDeuda = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblMostrarPromedioDeuda = new System.Windows.Forms.Label();
            this.lblMostrarMenorDeuda = new System.Windows.Forms.Label();
            this.lblMostrarMayorDeuda = new System.Windows.Forms.Label();
            this.lblPromedioDeuda = new System.Windows.Forms.Label();
            this.lblMenorDeudaTitulo = new System.Windows.Forms.Label();
            this.lblMayorDeudaTitulo = new System.Windows.Forms.Label();
            this.btnImprimirReporte = new System.Windows.Forms.Button();
            this.btnGenerarReporte = new System.Windows.Forms.Button();
            this.btnListar = new System.Windows.Forms.Button();
            this.dgvSociosActividad = new System.Windows.Forms.DataGridView();
            this.colDNI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeuda = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prtDocumento = new System.Drawing.Printing.PrintDocument();
            this.prtImprimir = new System.Windows.Forms.PrintDialog();
            this.grpListarClientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSociosActividad)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbActividad
            // 
            this.cmbActividad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbActividad.FormattingEnabled = true;
            this.cmbActividad.Location = new System.Drawing.Point(142, 10);
            this.cmbActividad.Name = "cmbActividad";
            this.cmbActividad.Size = new System.Drawing.Size(419, 21);
            this.cmbActividad.TabIndex = 3;
            // 
            // lblCiudad
            // 
            this.lblCiudad.AutoSize = true;
            this.lblCiudad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblCiudad.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCiudad.ForeColor = System.Drawing.Color.White;
            this.lblCiudad.Location = new System.Drawing.Point(15, 11);
            this.lblCiudad.Name = "lblCiudad";
            this.lblCiudad.Size = new System.Drawing.Size(87, 21);
            this.lblCiudad.TabIndex = 2;
            this.lblCiudad.Text = "Actividad:";
            // 
            // grpListarClientes
            // 
            this.grpListarClientes.Controls.Add(this.lblMostrarTotalDeuda);
            this.grpListarClientes.Controls.Add(this.label2);
            this.grpListarClientes.Controls.Add(this.lblMostrarPromedioDeuda);
            this.grpListarClientes.Controls.Add(this.lblMostrarMenorDeuda);
            this.grpListarClientes.Controls.Add(this.lblMostrarMayorDeuda);
            this.grpListarClientes.Controls.Add(this.lblPromedioDeuda);
            this.grpListarClientes.Controls.Add(this.lblMenorDeudaTitulo);
            this.grpListarClientes.Controls.Add(this.lblMayorDeudaTitulo);
            this.grpListarClientes.Controls.Add(this.btnImprimirReporte);
            this.grpListarClientes.Controls.Add(this.btnGenerarReporte);
            this.grpListarClientes.Controls.Add(this.btnListar);
            this.grpListarClientes.Controls.Add(this.dgvSociosActividad);
            this.grpListarClientes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpListarClientes.Location = new System.Drawing.Point(14, 50);
            this.grpListarClientes.Name = "grpListarClientes";
            this.grpListarClientes.Size = new System.Drawing.Size(551, 635);
            this.grpListarClientes.TabIndex = 4;
            this.grpListarClientes.TabStop = false;
            this.grpListarClientes.Text = "Consulta de datos";
            // 
            // lblMostrarTotalDeuda
            // 
            this.lblMostrarTotalDeuda.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarTotalDeuda.Location = new System.Drawing.Point(386, 532);
            this.lblMostrarTotalDeuda.Name = "lblMostrarTotalDeuda";
            this.lblMostrarTotalDeuda.Size = new System.Drawing.Size(143, 22);
            this.lblMostrarTotalDeuda.TabIndex = 19;
            this.lblMostrarTotalDeuda.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(189, 533);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 21);
            this.label2.TabIndex = 18;
            this.label2.Text = "Total deuda:";
            // 
            // lblMostrarPromedioDeuda
            // 
            this.lblMostrarPromedioDeuda.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarPromedioDeuda.Location = new System.Drawing.Point(386, 491);
            this.lblMostrarPromedioDeuda.Name = "lblMostrarPromedioDeuda";
            this.lblMostrarPromedioDeuda.Size = new System.Drawing.Size(143, 22);
            this.lblMostrarPromedioDeuda.TabIndex = 17;
            this.lblMostrarPromedioDeuda.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMostrarMenorDeuda
            // 
            this.lblMostrarMenorDeuda.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarMenorDeuda.Location = new System.Drawing.Point(386, 448);
            this.lblMostrarMenorDeuda.Name = "lblMostrarMenorDeuda";
            this.lblMostrarMenorDeuda.Size = new System.Drawing.Size(143, 24);
            this.lblMostrarMenorDeuda.TabIndex = 16;
            this.lblMostrarMenorDeuda.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMostrarMayorDeuda
            // 
            this.lblMostrarMayorDeuda.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarMayorDeuda.Location = new System.Drawing.Point(387, 411);
            this.lblMostrarMayorDeuda.Name = "lblMostrarMayorDeuda";
            this.lblMostrarMayorDeuda.Size = new System.Drawing.Size(143, 23);
            this.lblMostrarMayorDeuda.TabIndex = 15;
            this.lblMostrarMayorDeuda.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPromedioDeuda
            // 
            this.lblPromedioDeuda.AutoSize = true;
            this.lblPromedioDeuda.Location = new System.Drawing.Point(189, 492);
            this.lblPromedioDeuda.Name = "lblPromedioDeuda";
            this.lblPromedioDeuda.Size = new System.Drawing.Size(164, 21);
            this.lblPromedioDeuda.TabIndex = 14;
            this.lblPromedioDeuda.Text = "Promedio de deuda:";
            // 
            // lblMenorDeudaTitulo
            // 
            this.lblMenorDeudaTitulo.AutoSize = true;
            this.lblMenorDeudaTitulo.Location = new System.Drawing.Point(189, 451);
            this.lblMenorDeudaTitulo.Name = "lblMenorDeudaTitulo";
            this.lblMenorDeudaTitulo.Size = new System.Drawing.Size(116, 21);
            this.lblMenorDeudaTitulo.TabIndex = 13;
            this.lblMenorDeudaTitulo.Text = "Menor deuda:";
            // 
            // lblMayorDeudaTitulo
            // 
            this.lblMayorDeudaTitulo.AutoSize = true;
            this.lblMayorDeudaTitulo.Location = new System.Drawing.Point(190, 413);
            this.lblMayorDeudaTitulo.Name = "lblMayorDeudaTitulo";
            this.lblMayorDeudaTitulo.Size = new System.Drawing.Size(115, 21);
            this.lblMayorDeudaTitulo.TabIndex = 12;
            this.lblMayorDeudaTitulo.Text = "Mayor deuda:";
            // 
            // btnImprimirReporte
            // 
            this.btnImprimirReporte.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimirReporte.Location = new System.Drawing.Point(101, 587);
            this.btnImprimirReporte.Name = "btnImprimirReporte";
            this.btnImprimirReporte.Size = new System.Drawing.Size(124, 42);
            this.btnImprimirReporte.TabIndex = 9;
            this.btnImprimirReporte.Text = "Imprimir";
            this.btnImprimirReporte.UseVisualStyleBackColor = true;
            this.btnImprimirReporte.Click += new System.EventHandler(this.btnImprimirReporte_Click);
            // 
            // btnGenerarReporte
            // 
            this.btnGenerarReporte.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerarReporte.Location = new System.Drawing.Point(245, 586);
            this.btnGenerarReporte.Name = "btnGenerarReporte";
            this.btnGenerarReporte.Size = new System.Drawing.Size(121, 43);
            this.btnGenerarReporte.TabIndex = 8;
            this.btnGenerarReporte.Text = "Exportar";
            this.btnGenerarReporte.UseVisualStyleBackColor = true;
            this.btnGenerarReporte.Click += new System.EventHandler(this.btnGenerarReporte_Click);
            // 
            // btnListar
            // 
            this.btnListar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnListar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListar.ForeColor = System.Drawing.Color.White;
            this.btnListar.Location = new System.Drawing.Point(388, 587);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(143, 42);
            this.btnListar.TabIndex = 7;
            this.btnListar.Text = "Listar";
            this.btnListar.UseVisualStyleBackColor = false;
            this.btnListar.Click += new System.EventHandler(this.btnListar_Click);
            // 
            // dgvSociosActividad
            // 
            this.dgvSociosActividad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSociosActividad.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDNI,
            this.colNombre,
            this.colDeuda});
            this.dgvSociosActividad.Location = new System.Drawing.Point(17, 26);
            this.dgvSociosActividad.Name = "dgvSociosActividad";
            this.dgvSociosActividad.Size = new System.Drawing.Size(514, 366);
            this.dgvSociosActividad.TabIndex = 0;
            // 
            // colDNI
            // 
            this.colDNI.HeaderText = "DNI";
            this.colDNI.Name = "colDNI";
            this.colDNI.Width = 80;
            // 
            // colNombre
            // 
            this.colNombre.HeaderText = "Nombre y apellido";
            this.colNombre.Name = "colNombre";
            this.colNombre.Width = 200;
            // 
            // colDeuda
            // 
            this.colDeuda.HeaderText = "Deuda";
            this.colDeuda.Name = "colDeuda";
            this.colDeuda.Width = 150;
            // 
            // prtDocumento
            // 
            this.prtDocumento.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.prtDocumento_PrintPage);
            // 
            // prtImprimir
            // 
            this.prtImprimir.UseEXDialog = true;
            // 
            // frmListadoSociosPorActividad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SistemaGimnasioFinal.Properties.Resources.GimnasioFondoFormularios;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(579, 697);
            this.Controls.Add(this.grpListarClientes);
            this.Controls.Add(this.cmbActividad);
            this.Controls.Add(this.lblCiudad);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmListadoSociosPorActividad";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Listado de socios por actividad";
            this.Load += new System.EventHandler(this.frmListadoSociosPorActividad_Load);
            this.grpListarClientes.ResumeLayout(false);
            this.grpListarClientes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSociosActividad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbActividad;
        private System.Windows.Forms.Label lblCiudad;
        private System.Windows.Forms.GroupBox grpListarClientes;
        private System.Windows.Forms.Button btnImprimirReporte;
        private System.Windows.Forms.Button btnGenerarReporte;
        private System.Windows.Forms.Button btnListar;
        private System.Windows.Forms.DataGridView dgvSociosActividad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDNI;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeuda;
        private System.Drawing.Printing.PrintDocument prtDocumento;
        private System.Windows.Forms.PrintDialog prtImprimir;
        private System.Windows.Forms.Label lblMostrarTotalDeuda;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblMostrarPromedioDeuda;
        private System.Windows.Forms.Label lblMostrarMenorDeuda;
        private System.Windows.Forms.Label lblMostrarMayorDeuda;
        private System.Windows.Forms.Label lblPromedioDeuda;
        private System.Windows.Forms.Label lblMenorDeudaTitulo;
        private System.Windows.Forms.Label lblMayorDeudaTitulo;
    }
}