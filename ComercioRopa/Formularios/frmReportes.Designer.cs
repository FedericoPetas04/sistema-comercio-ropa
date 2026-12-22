namespace ComercioRopa.Formularios
{
    partial class frmReportes
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpReporte = new System.Windows.Forms.GroupBox();
            this.lstReportes = new System.Windows.Forms.ListBox();
            this.grpParametros = new System.Windows.Forms.GroupBox();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cboCategoria = new System.Windows.Forms.ComboBox();
            this.lblSinParametros = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.grpReporte.SuspendLayout();
            this.grpParametros.SuspendLayout();
            this.SuspendLayout();
            //
            // grpReporte
            //
            this.grpReporte.Controls.Add(this.lstReportes);
            this.grpReporte.Location = new System.Drawing.Point(12, 12);
            this.grpReporte.Name = "grpReporte";
            this.grpReporte.Size = new System.Drawing.Size(280, 260);
            this.grpReporte.TabIndex = 0;
            this.grpReporte.TabStop = false;
            this.grpReporte.Text = "Reporte";
            //
            // lstReportes
            //
            this.lstReportes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstReportes.FormattingEnabled = true;
            this.lstReportes.IntegralHeight = false;
            this.lstReportes.ItemHeight = 17;
            this.lstReportes.Location = new System.Drawing.Point(12, 22);
            this.lstReportes.Name = "lstReportes";
            this.lstReportes.Size = new System.Drawing.Size(256, 225);
            this.lstReportes.TabIndex = 0;
            this.lstReportes.SelectedIndexChanged += new System.EventHandler(this.lstReportes_SelectedIndexChanged);
            this.lstReportes.DoubleClick += new System.EventHandler(this.lstReportes_DoubleClick);
            //
            // grpParametros
            //
            this.grpParametros.Controls.Add(this.lblSinParametros);
            this.grpParametros.Controls.Add(this.cboCategoria);
            this.grpParametros.Controls.Add(this.lblCategoria);
            this.grpParametros.Controls.Add(this.dtpHasta);
            this.grpParametros.Controls.Add(this.lblHasta);
            this.grpParametros.Controls.Add(this.dtpDesde);
            this.grpParametros.Controls.Add(this.lblDesde);
            this.grpParametros.Location = new System.Drawing.Point(304, 12);
            this.grpParametros.Name = "grpParametros";
            this.grpParametros.Size = new System.Drawing.Size(284, 180);
            this.grpParametros.TabIndex = 1;
            this.grpParametros.TabStop = false;
            this.grpParametros.Text = "Parámetros";
            //
            // lblDesde
            //
            this.lblDesde.AutoSize = true;
            this.lblDesde.Location = new System.Drawing.Point(15, 32);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(42, 15);
            this.lblDesde.TabIndex = 0;
            this.lblDesde.Text = "&Desde:";
            //
            // dtpDesde
            //
            this.dtpDesde.CustomFormat = "dd/MM/yyyy";
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDesde.Location = new System.Drawing.Point(90, 28);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(170, 23);
            this.dtpDesde.TabIndex = 1;
            //
            // lblHasta
            //
            this.lblHasta.AutoSize = true;
            this.lblHasta.Location = new System.Drawing.Point(15, 65);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(40, 15);
            this.lblHasta.TabIndex = 2;
            this.lblHasta.Text = "&Hasta:";
            //
            // dtpHasta
            //
            this.dtpHasta.CustomFormat = "dd/MM/yyyy";
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHasta.Location = new System.Drawing.Point(90, 61);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(170, 23);
            this.dtpHasta.TabIndex = 3;
            //
            // lblCategoria
            //
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(15, 98);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(61, 15);
            this.lblCategoria.TabIndex = 4;
            this.lblCategoria.Text = "C&ategoría:";
            //
            // cboCategoria
            //
            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoria.FormattingEnabled = true;
            this.cboCategoria.Location = new System.Drawing.Point(90, 94);
            this.cboCategoria.Name = "cboCategoria";
            this.cboCategoria.Size = new System.Drawing.Size(170, 23);
            this.cboCategoria.TabIndex = 5;
            //
            // lblSinParametros
            //
            this.lblSinParametros.ForeColor = System.Drawing.Color.DimGray;
            this.lblSinParametros.Location = new System.Drawing.Point(15, 130);
            this.lblSinParametros.Name = "lblSinParametros";
            this.lblSinParametros.Size = new System.Drawing.Size(250, 36);
            this.lblSinParametros.TabIndex = 6;
            this.lblSinParametros.Text = "Este reporte no necesita parámetros.";
            //
            // lblDescripcion
            //
            this.lblDescripcion.ForeColor = System.Drawing.Color.DimGray;
            this.lblDescripcion.Location = new System.Drawing.Point(304, 202);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(284, 70);
            this.lblDescripcion.TabIndex = 2;
            this.lblDescripcion.Text = "Descripción del reporte";
            //
            // btnGenerar
            //
            this.btnGenerar.Location = new System.Drawing.Point(402, 284);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(90, 30);
            this.btnGenerar.TabIndex = 3;
            this.btnGenerar.Text = "&Generar";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            //
            // btnCerrar
            //
            this.btnCerrar.Location = new System.Drawing.Point(498, 284);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(90, 30);
            this.btnCerrar.TabIndex = 4;
            this.btnCerrar.Text = "Ce&rrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            //
            // frmReportes
            //
            this.AcceptButton = this.btnGenerar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(600, 326);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.grpParametros);
            this.Controls.Add(this.grpReporte);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReportes";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Centro de reportes";
            this.Load += new System.EventHandler(this.frmReportes_Load);
            this.grpReporte.ResumeLayout(false);
            this.grpParametros.ResumeLayout(false);
            this.grpParametros.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReporte;
        private System.Windows.Forms.ListBox lstReportes;
        private System.Windows.Forms.GroupBox grpParametros;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Label lblSinParametros;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Button btnCerrar;
    }
}
