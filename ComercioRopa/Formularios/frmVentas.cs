using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Entidades;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>E · Punto de venta. F2 cliente · F4 producto · F3/Supr quitar · F5 consultar · F12 finalizar · Esc cancelar.</summary>
    public partial class frmVentas : Form
    {
        // Id 1 = CONSUMIDOR FINAL y Efectivo
        private const int IdConsumidorFinal = 1;
        private const int IdMetodoEfectivo = 1;

        // Carrito en memoria (la grilla lo muestra sola)
        private readonly BindingList<ItemVenta> carrito = new BindingList<ItemVenta>();

        private int idCliente;              // cliente actual
        private bool discriminaIva;         // true = RI (comprobante A)
        private DataRow productoElegido;    // elegido con F4, falta la cantidad
        private int? ultimaVenta;           // última venta grabada acá

        public frmVentas()
        {
            InitializeComponent();

            // Columnas del diseñador (si no, agrega columnas de más)
            dgvDetalle.AutoGenerateColumns = false;
            bsDetalle.DataSource = carrito;
        }

        // ================= Carga =================

        private void frmVentas_Load(object sender, EventArgs e)
        {
            lblVendedor.Text = "Vendedor: " + Sesion.Nombre;
            ActualizarReloj();
            tmrReloj.Start();

            // Métodos de pago activos
            try
            {
                cboMetodoPago.DisplayMember = "descripcion";
                cboMetodoPago.ValueMember = "id_metodo_pago";
                cboMetodoPago.DataSource = AuxiliarDatos.Listar(TablaAuxiliar.MetodosPago, true);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }

            NuevaVenta();
            ActiveControl = btnBuscarProducto;   // Focus() no anda en Load
        }

        // Venta nueva: carrito vacío, CONSUMIDOR FINAL y efectivo
        private void NuevaVenta()
        {
            carrito.Clear();
            LimpiarProducto();
            CargarCliente(IdConsumidorFinal);

            cboMetodoPago.SelectedValue = IdMetodoEfectivo;
            if (cboMetodoPago.SelectedIndex < 0 && cboMetodoPago.Items.Count > 0)
                cboMetodoPago.SelectedIndex = 0;   // si "Efectivo" estuviera dado de baja

            lblNroVenta.Text = ultimaVenta == null
                ? "Venta nueva"
                : "Venta nueva   ·   última registrada: Nº " + ultimaVenta.Value.ToString("00000000");

            ActualizarTotales();
            btnBuscarProducto.Focus();
        }

        // ================= Reloj =================

        private void tmrReloj_Tick(object sender, EventArgs e)
        {
            ActualizarReloj();
        }

        private void ActualizarReloj()
        {
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // ================= Cliente =================

        // Muestra el cliente (false si no existe o está de baja)
        private bool CargarCliente(int id)
        {
            try
            {
                DataRow cliente = ClienteDatos.Obtener(id);
                if (cliente == null || !Convert.ToBoolean(cliente["activo"]))
                {
                    Mensajes.Advertencia("El cliente no existe o está dado de baja.");
                    return false;
                }

                idCliente = id;
                txtIdCliente.Text = id.ToString();
                lblRazonSocial.Text = cliente["razon_social"].ToString();

                string cuitDni = cliente["cuit_dni"] == DBNull.Value ? "" : "   ·   CUIT/DNI: " + cliente["cuit_dni"];
                lblCondicionIva.Text = "Condición IVA: " + cliente["condicion_iva"] + cuitDni;
                lblTipoComprobante.Text = "Comprobante " + cliente["tipo_comprobante"];
                discriminaIva = Convert.ToBoolean(cliente["discrimina_iva"]);

                ActualizarTotales();   // con un RI aparecen neto e IVA
                return true;
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
                return false;
            }
        }

        // F2 · elegir cliente
        private void BuscarCliente()
        {
            using (frmBuscarCliente f = new frmBuscarCliente())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    CargarCliente(f.IdClienteSeleccionado);
            }
            btnBuscarProducto.Focus();
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            BuscarCliente();
        }

        // ================= Producto elegido =================

        // F4 · elegir producto, después cantidad y Enter
        private void BuscarProducto()
        {
            using (frmBuscarProducto f = new frmBuscarProducto())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    ElegirProducto(f.IdProductoSeleccionado);
            }
        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            BuscarProducto();
        }

        // Muestra el producto elegido
        private void ElegirProducto(int idProducto)
        {
            try
            {
                DataRow producto = ProductoDatos.Obtener(idProducto);
                if (producto == null || !Convert.ToBoolean(producto["activo"]))
                {
                    Mensajes.Advertencia("El producto no existe o está dado de baja.");
                    return;
                }

                productoElegido = producto;
                int enCarrito = CantidadEnCarrito(idProducto);

                lblProductoInfo.Text = string.Format("{0} · {1} · {2} · {3:C2} · Stock: {4}",
                    producto["descripcion"], producto["talle"], producto["color"],
                    Convert.ToDecimal(producto["precio_venta"]), producto["stock"]);
                if (enCarrito > 0)
                    lblProductoInfo.Text += "  (ya hay " + enCarrito + " en esta venta)";
                lblProductoInfo.ForeColor = SystemColors.ControlText;

                // Enter = Agregar
                nudCantidad.Value = 1;
                btnAgregar.Enabled = true;
                nudCantidad.Focus();
                nudCantidad.Select(0, nudCantidad.Text.Length);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        // Limpia el recuadro Producto
        private void LimpiarProducto()
        {
            productoElegido = null;
            lblProductoInfo.Text = "Elegí un producto con \"Buscar producto (F4)\".";
            lblProductoInfo.ForeColor = Color.DimGray;
            nudCantidad.Value = 1;
            btnAgregar.Enabled = false;
        }

        // ================= Carrito =================

        // Renglón de ese producto (o null)
        private ItemVenta BuscarEnCarrito(int idProducto)
        {
            return carrito.FirstOrDefault(i => i.IdProducto == idProducto);
        }

        private int CantidadEnCarrito(int idProducto)
        {
            ItemVenta item = BuscarEnCarrito(idProducto);
            return item == null ? 0 : item.Cantidad;
        }

        // Agrega al carrito (si ya está, suma la cantidad)
        private void AgregarProducto()
        {
            if (productoElegido == null)
            {
                Mensajes.Advertencia("Primero elegí un producto con \"Buscar producto (F4)\".");
                return;
            }

            int idProducto = Convert.ToInt32(productoElegido["id_producto"]);
            string descripcion = productoElegido["descripcion"].ToString();
            int stock = Convert.ToInt32(productoElegido["stock"]);
            int cantidad = (int)nudCantidad.Value;

            // Controla stock (la base controla igual)
            ItemVenta item = BuscarEnCarrito(idProducto);
            int cantidadTotal = cantidad + (item == null ? 0 : item.Cantidad);
            if (cantidadTotal > stock)
            {
                Mensajes.Advertencia("Stock insuficiente para \"" + descripcion + "\": hay " + stock +
                                     " y la venta llevaría " + cantidadTotal + ".");
                nudCantidad.Focus();
                return;
            }

            if (item == null)
            {
                item = new ItemVenta
                {
                    IdProducto = idProducto,
                    Descripcion = descripcion,
                    Talle = productoElegido["talle"].ToString(),
                    Color = productoElegido["color"].ToString(),
                    PrecioUnitario = Convert.ToDecimal(productoElegido["precio_venta"]),
                    Cantidad = cantidad,
                    StockDisponible = stock
                };
                carrito.Add(item);   // la grilla se entera sola (BindingList)
            }
            else
            {
                item.Cantidad = cantidadTotal;
                item.StockDisponible = stock;
                bsDetalle.ResetBindings(false);   // refresca la grilla a mano
            }

            // Selecciona el renglón agregado
            int indice = carrito.IndexOf(item);
            if (indice >= 0 && indice < dgvDetalle.Rows.Count)
                dgvDetalle.CurrentCell = dgvDetalle.Rows[indice].Cells[colDescripcion.Index];

            LimpiarProducto();
            ActualizarTotales();
            btnBuscarProducto.Focus();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AgregarProducto();
        }

        // F3 / Supr · quita el renglón
        private void QuitarRenglon()
        {
            if (dgvDetalle.CurrentRow == null)
                return;

            ItemVenta item = (ItemVenta)dgvDetalle.CurrentRow.DataBoundItem;
            carrito.Remove(item);
            ActualizarTotales();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            QuitarRenglon();
        }

        // Supr en la grilla = quitar (solo ahí: en un texto borra)
        private void dgvDetalle_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                QuitarRenglon();
                e.Handled = true;
            }
        }

        // ================= Totales =================

        // Igual que spu_cerrarVenta: neto = total / 1,21 (redondea como SQL)
        private void ActualizarTotales()
        {
            decimal total = carrito.Sum(i => i.Subtotal);
            decimal neto = Math.Round(total / 1.21m, 2, MidpointRounding.AwayFromZero);
            decimal iva = total - neto;

            lblTotal.Text = total.ToString("C2");
            lblNeto.Text = neto.ToString("C2");
            lblIva.Text = iva.ToString("C2");

            // Neto e IVA solo en comprobante A
            lblNetoTitulo.Visible = discriminaIva;
            lblNeto.Visible = discriminaIva;
            lblIvaTitulo.Visible = discriminaIva;
            lblIva.Visible = discriminaIva;

            int articulos = carrito.Sum(i => i.Cantidad);
            lblCantArticulos.Text = "Artículos: " + articulos + "   ·   Renglones: " + carrito.Count;

            bool hayItems = carrito.Count > 0;
            btnFinalizar.Enabled = hayItems;
            btnQuitar.Enabled = hayItems;
            btnCancelar.Enabled = hayItems;
        }

        // ================= Finalizar =================

        // F12 · valida, confirma y graba (si falla, el carrito queda)
        private void Finalizar()
        {
            if (carrito.Count == 0)
            {
                Mensajes.Advertencia("La venta no tiene productos.");
                return;
            }
            if (cboMetodoPago.SelectedValue == null)
            {
                Mensajes.Advertencia("Elegí el método de pago.");
                cboMetodoPago.Focus();
                return;
            }

            decimal total = carrito.Sum(i => i.Subtotal);
            if (!Mensajes.Confirmar("¿Confirmar la venta por " + total.ToString("C2") + "?\n\n" +
                                    "Cliente: " + lblRazonSocial.Text + "\n" +
                                    "Pago: " + cboMetodoPago.Text))
                return;

            int idVenta;
            try
            {
                Cursor = Cursors.WaitCursor;
                idVenta = VentaDatos.Registrar(idCliente, Sesion.IdUsuario,
                                               Convert.ToInt32(cboMetodoPago.SelectedValue), carrito);
            }
            catch (Exception ex)
            {
                // Ej.: falta stock → se deshizo todo
                Cursor = Cursors.Default;
                Mensajes.MostrarError(ex);
                return;
            }
            Cursor = Cursors.Default;

            ultimaVenta = idVenta;
            if (Mensajes.Confirmar("Venta Nº " + idVenta.ToString("00000000") + " registrada.\n\n¿Imprimir el comprobante?"))
                Impresiones.Comprobante(this, idVenta);

            NuevaVenta();
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            Finalizar();
        }

        // ================= Cancelar, consultar y cerrar =================

        // Esc · descarta la venta (pregunta)
        private void CancelarVenta()
        {
            if (carrito.Count == 0)
                return;
            if (Mensajes.Confirmar("¿Cancelar la venta en curso? Se van a quitar todos los productos."))
                NuevaVenta();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            CancelarVenta();
        }

        // F5 · consultar ventas
        private void ConsultarVentas()
        {
            using (frmConsultaVentas f = new frmConsultaVentas())
            {
                f.ShowDialog(this);
            }
        }

        private void btnConsultarVentas_Click(object sender, EventArgs e)
        {
            ConsultarVentas();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Atajos de teclado (KeyPreview = true)
        private void frmVentas_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2: BuscarCliente(); break;
                case Keys.F3: QuitarRenglon(); break;
                case Keys.F4: BuscarProducto(); break;
                case Keys.F5: ConsultarVentas(); break;
                case Keys.F12: Finalizar(); break;
                case Keys.Escape:
                    if (carrito.Count > 0)
                        CancelarVenta();
                    else
                        Close();
                    break;
                default:
                    return;   // otra tecla: sigue normal
            }
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        // Venta sin finalizar: pregunta antes de cerrar
        private void frmVentas_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && carrito.Count > 0 &&
                !Mensajes.Confirmar("Hay una venta en curso sin finalizar. ¿Cerrar igual?"))
            {
                e.Cancel = true;
                return;
            }
            tmrReloj.Stop();
        }
    }
}
