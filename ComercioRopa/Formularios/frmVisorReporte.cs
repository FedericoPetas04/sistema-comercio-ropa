using System;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>Un solo visor para todos los reportes.</summary>
    public partial class frmVisorReporte : Form
    {
        private readonly string reporte;                 // .rdlc sin extensión (ej. "rptClientes")
        private readonly ReportDataSource[] fuentes;     // nombre = DataSet del .rdlc
        private readonly ReportParameter[] parametros;   // puede ser null
        private bool enVistaImpresion;                   // ya pasó a vista de impresión

        public frmVisorReporte(string reporte, string titulo, ReportDataSource[] fuentes, ReportParameter[] parametros = null)
        {
            InitializeComponent();
            this.reporte = reporte;
            this.fuentes = fuentes;
            this.parametros = parametros;
            Text = titulo;
        }

        private void frmVisorReporte_Load(object sender, EventArgs e)
        {
            try
            {
                // 1) El .rdlc está dentro del .exe (recurso incrustado)
                rpvVisor.LocalReport.ReportEmbeddedResource = "ComercioRopa.Reportes." + reporte + ".rdlc";

                // 2) Datos
                rpvVisor.LocalReport.DataSources.Clear();
                foreach (ReportDataSource fuente in fuentes)
                    rpvVisor.LocalReport.DataSources.Add(fuente);

                // 3) Parámetros
                if (parametros != null)
                    rpvVisor.LocalReport.SetParameters(parametros);

                // 4) Procesa (al terminar: RenderingComplete)
                rpvVisor.ZoomMode = ZoomMode.PageWidth;
                rpvVisor.RefreshReport();
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        // Pasa a vista de impresión. Solo acá antes falla o corta el proceso
        private void rpvVisor_RenderingComplete(object sender, RenderingCompleteEventArgs e)
        {
            if (enVistaImpresion || e.Exception != null)
                return;

            enVistaImpresion = true;
            rpvVisor.SetDisplayMode(DisplayMode.PrintLayout);
            rpvVisor.ZoomMode = ZoomMode.PageWidth;
        }

        // Esc cierra
        private void frmVisorReporte_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        }
    }
}
