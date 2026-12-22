namespace ComercioRopa.Formularios
{
    partial class frmVisorReporte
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
            this.rpvVisor = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            //
            // rpvVisor
            //
            this.rpvVisor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rpvVisor.Location = new System.Drawing.Point(0, 0);
            this.rpvVisor.Name = "rpvVisor";
            this.rpvVisor.Size = new System.Drawing.Size(984, 661);
            this.rpvVisor.TabIndex = 0;
            this.rpvVisor.RenderingComplete += new Microsoft.Reporting.WinForms.RenderingCompleteEventHandler(this.rpvVisor_RenderingComplete);
            //
            // frmVisorReporte
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.rpvVisor);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.Name = "frmVisorReporte";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Vista previa";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmVisorReporte_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmVisorReporte_KeyDown);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rpvVisor;
    }
}
