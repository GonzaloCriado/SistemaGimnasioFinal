namespace SistemaGimnasioFinal
{
    partial class frmConsultasDeUnSocio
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
            this.cmbNombreSocio = new System.Windows.Forms.ComboBox();
            this.btnMostrarSocio = new System.Windows.Forms.Button();
            this.lblNombreSocio = new System.Windows.Forms.Label();
            this.grbDatosSocio = new System.Windows.Forms.GroupBox();
            this.lblMostrarDeuda = new System.Windows.Forms.Label();
            this.lblDeuda = new System.Windows.Forms.Label();
            this.lblMostrarActividad = new System.Windows.Forms.Label();
            this.lblActividad = new System.Windows.Forms.Label();
            this.lblMostrarBarrio = new System.Windows.Forms.Label();
            this.lblBarrio = new System.Windows.Forms.Label();
            this.lblMostrarDomicilio = new System.Windows.Forms.Label();
            this.lblDomicilio = new System.Windows.Forms.Label();
            this.lblMostrarDni = new System.Windows.Forms.Label();
            this.lblDni = new System.Windows.Forms.Label();
            this.grbDatosSocio.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbNombreSocio
            // 
            this.cmbNombreSocio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNombreSocio.FormattingEnabled = true;
            this.cmbNombreSocio.Location = new System.Drawing.Point(228, 23);
            this.cmbNombreSocio.Name = "cmbNombreSocio";
            this.cmbNombreSocio.Size = new System.Drawing.Size(237, 21);
            this.cmbNombreSocio.TabIndex = 6;
            this.cmbNombreSocio.SelectedIndexChanged += new System.EventHandler(this.cmbNombreSocio_SelectedIndexChanged);
            // 
            // btnMostrarSocio
            // 
            this.btnMostrarSocio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnMostrarSocio.Enabled = false;
            this.btnMostrarSocio.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMostrarSocio.ForeColor = System.Drawing.Color.White;
            this.btnMostrarSocio.Location = new System.Drawing.Point(228, 63);
            this.btnMostrarSocio.Name = "btnMostrarSocio";
            this.btnMostrarSocio.Size = new System.Drawing.Size(237, 31);
            this.btnMostrarSocio.TabIndex = 5;
            this.btnMostrarSocio.Text = "Mostrar datos";
            this.btnMostrarSocio.UseVisualStyleBackColor = false;
            this.btnMostrarSocio.Click += new System.EventHandler(this.btnMostrarSocio_Click);
            // 
            // lblNombreSocio
            // 
            this.lblNombreSocio.AutoSize = true;
            this.lblNombreSocio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblNombreSocio.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreSocio.ForeColor = System.Drawing.Color.White;
            this.lblNombreSocio.Location = new System.Drawing.Point(11, 22);
            this.lblNombreSocio.Name = "lblNombreSocio";
            this.lblNombreSocio.Size = new System.Drawing.Size(149, 21);
            this.lblNombreSocio.TabIndex = 4;
            this.lblNombreSocio.Text = "Nombre del socio:";
            // 
            // grbDatosSocio
            // 
            this.grbDatosSocio.Controls.Add(this.lblMostrarDeuda);
            this.grbDatosSocio.Controls.Add(this.lblDeuda);
            this.grbDatosSocio.Controls.Add(this.lblMostrarActividad);
            this.grbDatosSocio.Controls.Add(this.lblActividad);
            this.grbDatosSocio.Controls.Add(this.lblMostrarBarrio);
            this.grbDatosSocio.Controls.Add(this.lblBarrio);
            this.grbDatosSocio.Controls.Add(this.lblMostrarDomicilio);
            this.grbDatosSocio.Controls.Add(this.lblDomicilio);
            this.grbDatosSocio.Controls.Add(this.lblMostrarDni);
            this.grbDatosSocio.Controls.Add(this.lblDni);
            this.grbDatosSocio.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbDatosSocio.Location = new System.Drawing.Point(12, 112);
            this.grbDatosSocio.Name = "grbDatosSocio";
            this.grbDatosSocio.Size = new System.Drawing.Size(453, 246);
            this.grbDatosSocio.TabIndex = 7;
            this.grbDatosSocio.TabStop = false;
            this.grbDatosSocio.Text = "Datos del socio";
            // 
            // lblMostrarDeuda
            // 
            this.lblMostrarDeuda.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarDeuda.Location = new System.Drawing.Point(212, 202);
            this.lblMostrarDeuda.Name = "lblMostrarDeuda";
            this.lblMostrarDeuda.Size = new System.Drawing.Size(213, 31);
            this.lblMostrarDeuda.TabIndex = 17;
            this.lblMostrarDeuda.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDeuda
            // 
            this.lblDeuda.AutoSize = true;
            this.lblDeuda.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeuda.Location = new System.Drawing.Point(17, 206);
            this.lblDeuda.Name = "lblDeuda";
            this.lblDeuda.Size = new System.Drawing.Size(61, 21);
            this.lblDeuda.TabIndex = 16;
            this.lblDeuda.Text = "Deuda:";
            // 
            // lblMostrarActividad
            // 
            this.lblMostrarActividad.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarActividad.Location = new System.Drawing.Point(212, 159);
            this.lblMostrarActividad.Name = "lblMostrarActividad";
            this.lblMostrarActividad.Size = new System.Drawing.Size(213, 31);
            this.lblMostrarActividad.TabIndex = 15;
            this.lblMostrarActividad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblActividad
            // 
            this.lblActividad.AutoSize = true;
            this.lblActividad.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActividad.Location = new System.Drawing.Point(17, 163);
            this.lblActividad.Name = "lblActividad";
            this.lblActividad.Size = new System.Drawing.Size(83, 21);
            this.lblActividad.TabIndex = 14;
            this.lblActividad.Text = "Actividad:";
            // 
            // lblMostrarBarrio
            // 
            this.lblMostrarBarrio.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarBarrio.Location = new System.Drawing.Point(212, 117);
            this.lblMostrarBarrio.Name = "lblMostrarBarrio";
            this.lblMostrarBarrio.Size = new System.Drawing.Size(213, 31);
            this.lblMostrarBarrio.TabIndex = 13;
            this.lblMostrarBarrio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBarrio
            // 
            this.lblBarrio.AutoSize = true;
            this.lblBarrio.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBarrio.Location = new System.Drawing.Point(17, 121);
            this.lblBarrio.Name = "lblBarrio";
            this.lblBarrio.Size = new System.Drawing.Size(58, 21);
            this.lblBarrio.TabIndex = 12;
            this.lblBarrio.Text = "Barrio:";
            // 
            // lblMostrarDomicilio
            // 
            this.lblMostrarDomicilio.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarDomicilio.Location = new System.Drawing.Point(212, 72);
            this.lblMostrarDomicilio.Name = "lblMostrarDomicilio";
            this.lblMostrarDomicilio.Size = new System.Drawing.Size(213, 31);
            this.lblMostrarDomicilio.TabIndex = 11;
            this.lblMostrarDomicilio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDomicilio
            // 
            this.lblDomicilio.AutoSize = true;
            this.lblDomicilio.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDomicilio.Location = new System.Drawing.Point(17, 76);
            this.lblDomicilio.Name = "lblDomicilio";
            this.lblDomicilio.Size = new System.Drawing.Size(83, 21);
            this.lblDomicilio.TabIndex = 10;
            this.lblDomicilio.Text = "Domicilio:";
            // 
            // lblMostrarDni
            // 
            this.lblMostrarDni.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMostrarDni.Location = new System.Drawing.Point(212, 28);
            this.lblMostrarDni.Name = "lblMostrarDni";
            this.lblMostrarDni.Size = new System.Drawing.Size(213, 31);
            this.lblMostrarDni.TabIndex = 9;
            this.lblMostrarDni.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDni
            // 
            this.lblDni.AutoSize = true;
            this.lblDni.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDni.Location = new System.Drawing.Point(17, 32);
            this.lblDni.Name = "lblDni";
            this.lblDni.Size = new System.Drawing.Size(42, 21);
            this.lblDni.TabIndex = 8;
            this.lblDni.Text = "DNI:";
            // 
            // frmConsultasDeUnSocio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SistemaGimnasioFinal.Properties.Resources.GimnasioFondoFormularios;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(477, 371);
            this.Controls.Add(this.grbDatosSocio);
            this.Controls.Add(this.cmbNombreSocio);
            this.Controls.Add(this.btnMostrarSocio);
            this.Controls.Add(this.lblNombreSocio);
            this.Name = "frmConsultasDeUnSocio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Consulta de un socio";
            this.Load += new System.EventHandler(this.frmConsultasDeUnSocio_Load);
            this.grbDatosSocio.ResumeLayout(false);
            this.grbDatosSocio.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbNombreSocio;
        private System.Windows.Forms.Button btnMostrarSocio;
        private System.Windows.Forms.Label lblNombreSocio;
        private System.Windows.Forms.GroupBox grbDatosSocio;
        private System.Windows.Forms.Label lblMostrarDni;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.Label lblMostrarDeuda;
        private System.Windows.Forms.Label lblDeuda;
        private System.Windows.Forms.Label lblMostrarActividad;
        private System.Windows.Forms.Label lblActividad;
        private System.Windows.Forms.Label lblMostrarBarrio;
        private System.Windows.Forms.Label lblBarrio;
        private System.Windows.Forms.Label lblMostrarDomicilio;
        private System.Windows.Forms.Label lblDomicilio;
    }
}