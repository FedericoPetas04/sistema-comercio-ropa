using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>E · Consulta de ventas: filtros, detalle, reimprimir y anular (solo ADMIN).</summary>
    public partial class frmConsultaVentas : Form
    {
        private bool cargando;           // true = llenando (ignora eventos)
        private int? idClienteFiltro;    // null = todos los clientes
        private Font fuenteTachada;      // para las ANULADAS

        public frmConsultaVentas()
        {
            InitializeComponent();
        }

        // ================= Carga =================

        private void frmConsultaVentas_Load(object sender, EventArgs e)
        {
            // Por defecto: mes actual, todos los estados y clientes
            cargando = true;
            dtpDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpHasta.Value = DateTime.Today;
            cboEstado.Items.AddRange(new object[] { "(Todas)", "CERRADA", "ANULADA" });
            cboEstado.SelectedIndex = 0;
            txtCliente.Text = "(todos los clientes)";
            cargando = false;

            // Anular: solo ADMIN (RN04)
            btnAnular.Visible = Sesion.EsAdmin;

            CargarVentas(null);
        }

        // ================= Filtros =================

        // Fechas y estado: cualquier cambio vuelve a buscar
        private void Filtros_Changed(object sender, EventArgs e)
        {
            if (!cargando)
                CargarVentas(null);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarVentas(Grilla.IdSeleccionado(dgvVentas, "id_venta"));
        }

        // Filtrar por cliente
        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            using (frmBuscarCliente f = new frmBuscarCliente())
            {
                if (f.ShowDialog(this) != DialogResult.OK)
                    return;

                idClienteFiltro = f.IdClienteSeleccionado;
                txtCliente.Text = f.RazonSocialSeleccionada;
            }
            CargarVentas(null);
        }

        // Todos los clientes
        private void btnQuitarCliente_Click(object sender, EventArgs e)
        {
            idClienteFiltro = null;
            txtCliente.Text = "(todos los clientes)";
            CargarVentas(null);
        }

        // ================= Grilla de ventas =================

        // Busca, selecciona esa venta y arma el resumen
        private void CargarVentas(int? idSeleccionar)
        {
            // Fechas al revés: avisa en el resumen (sin MessageBox)
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                dgvVentas.DataSource = null;
                lblCantidadVentas.Text = "La fecha \"Desde\" no puede ser posterior a \"Hasta\".";
                lblCantidadVentas.ForeColor = Color.Firebrick;
                lblTotalPeriodo.Text = "";
                MostrarDetalle();
                ActualizarBotones();
                return;
            }
            lblCantidadVentas.ForeColor = Color.DimGray;

            string estado = cboEstado.SelectedIndex <= 0 ? null : cboEstado.Text;   // (Todas) = sin filtro

            cargando = true;
            try
            {
                DataTable ventas = VentaDatos.Listar(dtpDesde.Value, dtpHasta.Value, idClienteFiltro, estado);
                dgvVentas.DataSource = ventas;
                FormatearGrillaVentas();
                Grilla.Seleccionar(dgvVentas, "id_venta", idSeleccionar);

                // El total suma solo las CERRADAS
                int cerradas = 0;
                decimal total = 0;
                foreach (DataRow venta in ventas.Rows)
                {
                    if (venta["estado"].ToString() == "CERRADA")
                    {
                        cerradas++;
                        total += Convert.ToDecimal(venta["total"]);
                    }
                }
                // Singular o plural según la cantidad
                int anuladas = ventas.Rows.Count - cerradas;
                lblCantidadVentas.Text = Cantidad(ventas.Rows.Count, "venta", "ventas") + " (" +
                                         Cantidad(cerradas, "cerrada", "cerradas") + ", " +
                                         Cantidad(anuladas, "anulada", "anuladas") + ")";
                lblTotalPeriodo.Text = "Total cobrado (cerradas): " + total.ToString("C2");
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                cargando = false;
            }

            MostrarDetalle();
            ActualizarBotones();
        }

        // "1 venta" / "3 ventas"
        private static string Cantidad(int n, string singular, string plural)
        {
            return n + " " + (n == 1 ? singular : plural);
        }

        // Títulos, anchos y formatos
        private void FormatearGrillaVentas()
        {
            Grilla.Columna(dgvVentas, "id_venta", "Nº", 10, "00000000");
            Grilla.Columna(dgvVentas, "fecha", "Fecha", 17);
            dgvVentas.Columns["fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            Grilla.Columna(dgvVentas, "cliente", "Cliente", 28);
            Grilla.Columna(dgvVentas, "tipo_comprobante", "Comp.", 7);
            Grilla.Columna(dgvVentas, "metodo_pago", "Método", 14);
            Grilla.Columna(dgvVentas, "vendedor", "Vendedor", 15);
            Grilla.Columna(dgvVentas, "total", "Total", 13, "N2");
            Grilla.Columna(dgvVentas, "estado", "Estado", 11);
        }

        // Las ventas ANULADAS se ven en gris y tachadas
        private void dgvVentas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvVentas.Rows[e.RowIndex].Cells["estado"].Value.ToString() == "ANULADA")
            {
                if (fuenteTachada == null)
                    fuenteTachada = new Font(dgvVentas.Font, FontStyle.Strikeout);
                e.CellStyle.ForeColor = Color.Gray;
                e.CellStyle.Font = fuenteTachada;
            }
        }

        // Muestra el detalle de la fila. Ojo: CurrentCellChanged, no SelectionChanged
        private void dgvVentas_CurrentCellChanged(object sender, EventArgs e)
        {
            if (cargando)
                return;

            MostrarDetalle();
            ActualizarBotones();
        }

        // ================= Detalle =================

        // Renglones y, si está anulada, cuándo y por qué
        private void MostrarDetalle()
        {
            lblMotivo.Text = "";
            int? id = Grilla.IdSeleccionado(dgvVentas, "id_venta");
            if (id == null)
            {
                dgvDetalle.DataSource = null;
                lblDetalle.Text = "Detalle de la venta";
                return;
            }

            try
            {
                dgvDetalle.DataSource = VentaDatos.ObtenerDetalle(id.Value);
                Grilla.Ocultar(dgvDetalle, "id_venta", "id_producto", "codigo_barra");
                Grilla.Columna(dgvDetalle, "descripcion", "Descripción", 40);
                Grilla.Columna(dgvDetalle, "talle", "Talle", 10);
                Grilla.Columna(dgvDetalle, "color", "Color", 14);
                Grilla.Columna(dgvDetalle, "cantidad", "Cant.", 8, "N0");
                Grilla.Columna(dgvDetalle, "precio_unitario", "P. unitario", 14, "N2");
                Grilla.Columna(dgvDetalle, "precio_renglon", "Subtotal", 14, "N2");
                lblDetalle.Text = "Detalle de la venta Nº " + id.Value.ToString("00000000");

                if (EstadoSeleccionado() == "ANULADA")
                {
                    DataRow cabecera = VentaDatos.ObtenerCabecera(id.Value).Rows[0];
                    lblMotivo.Text = "Anulada el " + Convert.ToDateTime(cabecera["fecha_anulacion"]).ToString("dd/MM/yyyy HH:mm") +
                                     ". Motivo: " + cabecera["motivo_anulacion"];
                }
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        private string EstadoSeleccionado()
        {
            object estado = Grilla.Valor(dgvVentas, "estado");
            return estado == null ? null : estado.ToString();
        }

        // Reimprimir: cualquiera. Anular: solo CERRADAS
        private void ActualizarBotones()
        {
            bool hayVenta = dgvVentas.CurrentRow != null;
            btnReimprimir.Enabled = hayVenta;
            btnAnular.Enabled = hayVenta && EstadoSeleccionado() == "CERRADA";
        }

        // ================= Acciones =================

        // R4 · Comprobante
        private void btnReimprimir_Click(object sender, EventArgs e)
        {
            int? id = Grilla.IdSeleccionado(dgvVentas, "id_venta");
            if (id != null)
                Impresiones.Comprobante(this, id.Value);
        }

        // Anular: confirmar → motivo → anular (devuelve stock) → refrescar
        private void btnAnular_Click(object sender, EventArgs e)
        {
            int? id = Grilla.IdSeleccionado(dgvVentas, "id_venta");
            if (id == null || !Sesion.EsAdmin)
                return;

            decimal total = Convert.ToDecimal(Grilla.Valor(dgvVentas, "total"));
            if (!Mensajes.Confirmar("¿Anular la venta Nº " + id.Value.ToString("00000000") + " por " + total.ToString("C2") + "?\n\n" +
                                    "Se va a devolver al stock todo lo que se vendió."))
                return;

            string motivo;
            using (frmMotivoAnulacion f = new frmMotivoAnulacion(id.Value))
            {
                if (f.ShowDialog(this) != DialogResult.OK)
                    return;
                motivo = f.Motivo;
            }

            try
            {
                VentaDatos.Anular(id.Value, motivo);
                Mensajes.Info("La venta Nº " + id.Value.ToString("00000000") + " quedó ANULADA y se devolvió el stock.");
                CargarVentas(id);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Libera la fuente al cerrar
        private void frmConsultaVentas_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (fuenteTachada != null)
                fuenteTachada.Dispose();
        }
    }
}
