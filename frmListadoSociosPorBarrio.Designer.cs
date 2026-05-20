namespace SistemaGimnasioFinal
{
    partial class frmListadoSociosPorBarrio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListadoSociosPorBarrio));
            this.grpListarSocioBarrio = new System.Windows.Forms.GroupBox();
            this.lblMostrarTotalDeuda = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblMostrarCantidadSocios = new System.Windows.Forms.Label();
            this.lblCantSocios = new System.Windows.Forms.Label();
            this.btnImprimirReporte = new System.Windows.Forms.Button();
            this.btnGenerarReporte = new System.Windows.Forms.Button();
            this.btnListar = new System.Windows.Forms.Button();
            this.dgvSociosBarrio = new System.Windows.Forms.DataGridView();
            this.colDNI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeuda = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmbBarrio = new System.Windows.Forms.ComboBox();
            this.lblBarrio = new System.Windows.Forms.Label();
            this.prtImprimir = new System.Windows.Forms.PrintDialog();
            this.prtDocumento = new System.Drawing.Printing.PrintDocument();
            this.grpListarSocioBarrio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSociosBarrio)).BeginInit();
            this.SuspendLayout();
            // 
            // grpListarSocioBarrio
            // 
            this.grpListarSocioBarrio.Controls.Add(this.lblMostrarTotalDeuda);
            this.grpListarSocioBarrio.Controls.Add(this.label2);
            this.grpListarSocioBarrio.Controls.Add(this.lblMostrarCantidadSocios);
            this.grpListarSocioBarrio.Controls.Add(this.lblCantSocios);
            this.grpListarSocioBarrio.Controls.Add(this.btnImprimirReporte);
            this.grpListarSocioBarrio.Controls.Add(this.btnGenerarReporte);
            this.grpListarSocioBarrio.Controls.Add(this.btnListar);
            this.grpListarSocioBarrio.Controls.Add(this.dgvSociosBarrio);
            this.grpListarSocioBarrio.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpListarSocioBarrio.Location = new System.Drawing.Point(20, 48);
            this.grpListarSocioBarrio.Name = "grpListarSocioBarrio";
            this.grpListarSocioBarrio.Size = new System.Drawing.Size(551, 552);
            this.grpListarSocioBarrio.TabIndex = 7;
            this.grpListarSocioBarrio.TabStop = false;
            this.grpListarSocioBarrio.Text = "Consulta de datos";
            // 
            // lblMostrarTotalDeuda
            // 
            this.lblMostrarTotalDeuda.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarTotalDeuda.Location = new System.Drawing.Point(388, 454);
            this.lblMostrarTotalDeuda.Name = "lblMostrarTotalDeuda";
            this.lblMostrarTotalDeuda.Size = new System.Drawing.Size(143, 22);
            this.lblMostrarTotalDeuda.TabIndex = 19;
            this.lblMostrarTotalDeuda.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(191, 455);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 21);
            this.label2.TabIndex = 18;
            this.label2.Text = "Total deuda:";
            // 
            // lblMostrarCantidadSocios
            // 
            this.lblMostrarCantidadSocios.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarCantidadSocios.Location = new System.Drawing.Point(388, 413);
            this.lblMostrarCantidadSocios.Name = "lblMostrarCantidadSocios";
            this.lblMostrarCantidadSocios.Size = new System.Drawing.Size(143, 22);
            this.lblMostrarCantidadSocios.TabIndex = 17;
            this.lblMostrarCantidadSocios.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCantSocios
            // 
            this.lblCantSocios.AutoSize = true;
            this.lblCantSocios.Location = new System.Drawing.Point(191, 414);
            this.lblCantSocios.Name = "lblCantSocios";
            this.lblCantSocios.Size = new System.Drawing.Size(157, 21);
            this.lblCantSocios.TabIndex = 14;
            this.lblCantSocios.Text = "Cantidad de socios:";
            // 
            // btnImprimirReporte
            // 
            this.btnImprimirReporte.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimirReporte.Location = new System.Drawing.Point(101, 500);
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
            this.btnGenerarReporte.Location = new System.Drawing.Point(245, 499);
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
            this.btnListar.Location = new System.Drawing.Point(388, 500);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(143, 42);
            this.btnListar.TabIndex = 7;
            this.btnListar.Text = "Listar";
            this.btnListar.UseVisualStyleBackColor = false;
            this.btnListar.Click += new System.EventHandler(this.btnListar_Click);
            // 
            // dgvSociosBarrio
            // 
            this.dgvSociosBarrio.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSociosBarrio.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDNI,
            this.colNombre,
            this.colDeuda});
            this.dgvSociosBarrio.Location = new System.Drawing.Point(17, 26);
            this.dgvSociosBarrio.Name = "dgvSociosBarrio";
            this.dgvSociosBarrio.Size = new System.Drawing.Size(514, 366);
            this.dgvSociosBarrio.TabIndex = 0;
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
            // cmbBarrio
            // 
            this.cmbBarrio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBarrio.FormattingEnabled = true;
            this.cmbBarrio.Location = new System.Drawing.Point(148, 8);
            this.cmbBarrio.Name = "cmbBarrio";
            this.cmbBarrio.Size = new System.Drawing.Size(419, 21);
            this.cmbBarrio.TabIndex = 6;
            // 
            // lblBarrio
            // 
            this.lblBarrio.AutoSize = true;
            this.lblBarrio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblBarrio.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBarrio.ForeColor = System.Drawing.Color.White;
            this.lblBarrio.Location = new System.Drawing.Point(21, 9);
            this.lblBarrio.Name = "lblBarrio";
            this.lblBarrio.Size = new System.Drawing.Size(60, 21);
            this.lblBarrio.TabIndex = 5;
            this.lblBarrio.Text = "Barrio:";
            // 
            // prtImprimir
            // 
            this.prtImprimir.UseEXDialog = true;
            // 
            // prtDocumento
            // 
            this.prtDocumento.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.prtDocumento_PrintPage);
            // 
            // frmListadoSociosPorBarrio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SistemaGimnasioFinal.Properties.Resources.GimnasioFondoFormularios;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(588, 613);
            this.Controls.Add(this.grpListarSocioBarrio);
            this.Controls.Add(this.cmbBarrio);
            this.Controls.Add(this.lblBarrio);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmListadoSociosPorBarrio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Listado de socios por barrio";
            this.Load += new System.EventHandler(this.frmListadoSociosPorBarrio_Load);
            this.grpListarSocioBarrio.ResumeLayout(false);
            this.grpListarSocioBarrio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSociosBarrio)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpListarSocioBarrio;
        private System.Windows.Forms.Label lblMostrarTotalDeuda;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblMostrarCantidadSocios;
        private System.Windows.Forms.Label lblCantSocios;
        private System.Windows.Forms.Button btnImprimirReporte;
        private System.Windows.Forms.Button btnGenerarReporte;
        private System.Windows.Forms.Button btnListar;
        private System.Windows.Forms.DataGridView dgvSociosBarrio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDNI;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeuda;
        private System.Windows.Forms.ComboBox cmbBarrio;
        private System.Windows.Forms.Label lblBarrio;
        private System.Windows.Forms.PrintDialog prtImprimir;
        private System.Drawing.Printing.PrintDocument prtDocumento;
    }
}