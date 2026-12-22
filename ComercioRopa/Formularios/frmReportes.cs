using System;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Entidades;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>Centro de reportes. Sumar uno: enum + lista + Descripcion() + Generar().</summary>
    public partial class frmReportes : Form
    {
        // Mismo orden que lstReportes
        private enum Reporte { Clientes, ListaPrecios, StockBajo, VentasPorPeriodo }

        public frmReportes()
        {
            InitializeComponent();
        }

        private void frmReportes_Load(object sender, EventArgs e)
        {
            // Por defecto: mes actual y todas las categorías
            dtpDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpHasta.Value = DateTime.Today;
            try
            {
                Combos.LlenarConTodas(cboCategoria, AuxiliarDatos.Listar(TablaAuxiliar.Categorias, true), "id_categoria");
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }

            lstReportes.Items.AddRange(new object[]
            {
                "Listado de clientes",
                "Lista de precios y stock",
                "Stock bajo (reposición)",
                "Ventas por período"
            });
            lstReportes.SelectedIndex = 0;   // muestra sus parámetros
        }

        private Reporte ReporteElegido()
        {
            return (Reporte)lstReportes.SelectedIndex;
        }

        // ================= Parámetros =================

        // Muestra solo los parámetros del reporte elegido
        private void lstReportes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstReportes.SelectedIndex < 0)
                return;

            Reporte reporte = ReporteElegido();
            bool usaFechas = reporte == Reporte.VentasPorPeriodo;
            bool usaCategoria = reporte == Reporte.ListaPrecios || reporte == Reporte.StockBajo;

            lblDesde.Visible = usaFechas;
            dtpDesde.Visible = usaFechas;
            lblHasta.Visible = usaFechas;
            dtpHasta.Visible = usaFechas;
            lblCategoria.Visible = usaCategoria;
            cboCategoria.Visible = usaCategoria;
            lblSinParametros.Visible = !usaFechas && !usaCategoria;

            lblDescripcion.Text = Descripcion(reporte);
        }

        private static string Descripcion(Reporte reporte)
        {
            switch (reporte)
            {
                case Reporte.Clientes: return "Clientes activos agrupados por condición frente al IVA.";
                case Reporte.ListaPrecios: return "Productos activos con precio y stock, agrupados por categoría.";
                case Reporte.StockBajo: return "Productos con stock igual o menor al mínimo y cuánto falta reponer, de una categoría o de todas.";
                case Reporte.VentasPorPeriodo: return "Ventas cerradas entre dos fechas, agrupadas por día, con subtotales y total del período.";
                default: return "";
            }
        }

        // ================= Generar =================

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            Generar();
        }

        // Doble clic = generar
        private void lstReportes_DoubleClick(object sender, EventArgs e)
        {
            Generar();
        }

        // Abre el reporte elegido
        private void Generar()
        {
            if (lstReportes.SelectedIndex < 0)
                return;

            // Categoría elegida: null = "(Todas)"
            int? idCategoria = Combos.IdElegido(cboCategoria);
            string categoria = idCategoria == null ? "Todas" : cboCategoria.Text;

            switch (ReporteElegido())
            {
                case Reporte.Clientes:
                    Impresiones.ListadoClientes(this);
                    break;

                case Reporte.ListaPrecios:
                    Impresiones.ListaPrecios(this, idCategoria, categoria);
                    break;

                case Reporte.StockBajo:
                    Impresiones.StockBajo(this, idCategoria, categoria);
                    break;

                case Reporte.VentasPorPeriodo:
                    if (dtpDesde.Value.Date > dtpHasta.Value.Date)
                    {
                        Mensajes.Advertencia("La fecha \"Desde\" no puede ser posterior a \"Hasta\".");
                        dtpDesde.Focus();
                        return;
                    }
                    Impresiones.VentasPorPeriodo(this, dtpDesde.Value.Date, dtpHasta.Value.Date);
                    break;
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
