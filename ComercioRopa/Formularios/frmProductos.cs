using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Entidades;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>D · ABM de productos. VENDEDOR: solo consulta e imprime.</summary>
    public partial class frmProductos : Form
    {
        // Modos: mirar, nuevo, modificar
        private enum Modo { Consulta, Alta, Edicion }
        private Modo modo = Modo.Consulta;

        private bool cargando;   // true = llenando (ignora eventos)

        public frmProductos()
        {
            InitializeComponent();
        }

        // ================= Carga =================

        private void frmProductos_Load(object sender, EventArgs e)
        {
            AplicarPermisos();

            // Llenando combos: sin recargar la grilla
            cargando = true;
            try
            {
                CargarCombos();
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                cargando = false;
            }

            CargarProductos(null);
            SetModo(Modo.Consulta);
        }

        // VENDEDOR: sin botones de edición
        private void AplicarPermisos()
        {
            bool admin = Sesion.EsAdmin;
            btnNuevo.Visible = admin;
            btnNuevaVariante.Visible = admin;
            btnModificar.Visible = admin;
            btnEliminar.Visible = admin;
            btnGuardar.Visible = admin;
            btnCancelar.Visible = admin;
        }

        // Combos: filtro y datos (solo activos)
        private void CargarCombos()
        {
            DataTable categorias = AuxiliarDatos.Listar(TablaAuxiliar.Categorias, true);

            // Filtro: COPIA con "(Todas)" (así no se mueve junto al otro combo)
            DataTable filtro = categorias.Copy();
            DataRow todas = filtro.NewRow();
            todas["id_categoria"] = 0;
            todas["descripcion"] = "(Todas)";
            todas["activo"] = true;
            filtro.Rows.InsertAt(todas, 0);
            LlenarCombo(cboFiltroCategoria, filtro, "id_categoria");

            // Datos del producto
            LlenarCombo(cboCategoria, categorias, "id_categoria");
            LlenarCombo(cboTalle, AuxiliarDatos.Listar(TablaAuxiliar.Talles, true), "id_talle");
            LlenarCombo(cboColor, AuxiliarDatos.Listar(TablaAuxiliar.Colores, true), "id_color");
        }

        // Un combo muestra "descripcion" y guarda el id
        private static void LlenarCombo(ComboBox combo, DataTable datos, string columnaId)
        {
            combo.DisplayMember = "descripcion";
            combo.ValueMember = columnaId;
            combo.DataSource = datos;
        }

        // ================= Grilla y filtros =================

        // Categoría del filtro: null = "(Todas)"
        private int? CategoriaFiltro()
        {
            if (cboFiltroCategoria.SelectedValue == null)
                return null;

            int id = Convert.ToInt32(cboFiltroCategoria.SelectedValue);
            return id == 0 ? (int?)null : id;
        }

        // Llena la grilla y selecciona ese producto
        private void CargarProductos(int? idSeleccionar)
        {
            cargando = true;
            try
            {
                // Texto, categoría e inactivos: los filtra el SP
                DataTable productos = ProductoDatos.Listar(txtBuscar.Text, CategoriaFiltro(), !chkVerInactivos.Checked);

                // "Solo stock bajo": en memoria (DataView)
                DataView vista = productos.DefaultView;
                vista.RowFilter = chkSoloStockBajo.Checked ? "stock_bajo = true" : "";

                dgvProductos.DataSource = vista;
                FormatearGrilla();
                Grilla.Seleccionar(dgvProductos, "id_producto", idSeleccionar);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                cargando = false;
            }

            MostrarFilaActual();
            ActualizarControles();
        }

        // Títulos, anchos y formato (ids ocultos)
        private void FormatearGrilla()
        {
            Grilla.Ocultar(dgvProductos, "id_producto", "id_categoria", "id_talle", "id_color", "stock_bajo");
            Grilla.Columna(dgvProductos, "codigo_barra", "Cód. barra", 13);
            Grilla.Columna(dgvProductos, "descripcion", "Descripción", 26);
            Grilla.Columna(dgvProductos, "categoria", "Categoría", 12);
            Grilla.Columna(dgvProductos, "talle", "Talle", 6);
            Grilla.Columna(dgvProductos, "color", "Color", 9);
            Grilla.Columna(dgvProductos, "precio_costo", "P. costo", 10, "N2");
            Grilla.Columna(dgvProductos, "precio_venta", "P. venta", 10, "N2");
            Grilla.Columna(dgvProductos, "stock", "Stock", 7, "N0");
            Grilla.Columna(dgvProductos, "stock_minimo", "Mín.", 6, "N0");
            Grilla.Columna(dgvProductos, "activo", "Activo", 6);
        }

        // Colores: sin stock = salmón, stock bajo = amarillo
        private void dgvProductos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvProductos.Columns.Contains("stock"))
                return;

            DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];
            int stock = Convert.ToInt32(fila.Cells["stock"].Value);
            int minimo = Convert.ToInt32(fila.Cells["stock_minimo"].Value);

            if (stock == 0)
                e.CellStyle.BackColor = Color.Salmon;
            else if (stock <= minimo)
                e.CellStyle.BackColor = Color.Khaki;
        }

        // Los 4 filtros se combinan
        private void Filtros_Changed(object sender, EventArgs e)
        {
            if (cargando)
                return;

            CargarProductos(Grilla.IdSeleccionado(dgvProductos, "id_producto"));
        }

        // Saca los filtros (sin recargar 3 veces)
        private void LimpiarFiltros()
        {
            cargando = true;
            txtBuscar.Clear();
            cboFiltroCategoria.SelectedIndex = 0;   // "(Todas)"
            chkSoloStockBajo.Checked = false;
            cargando = false;
        }

        // Muestra el producto de la fila. Ojo: CurrentCellChanged, no SelectionChanged
        private void dgvProductos_CurrentCellChanged(object sender, EventArgs e)
        {
            if (cargando || modo != Modo.Consulta)
                return;

            MostrarFilaActual();
            ActualizarControles();
        }

        // ================= Campos =================

        // Fila elegida → campos (categoría, talle o color dado de baja = combo vacío)
        private void MostrarFilaActual()
        {
            epValidacion.Clear();

            DataGridViewRow fila = dgvProductos.CurrentRow;
            if (fila == null)
            {
                LimpiarCampos();
                return;
            }

            txtIdProducto.Text = fila.Cells["id_producto"].Value.ToString();
            txtCodigoBarra.Text = fila.Cells["codigo_barra"].Value.ToString();
            txtDescripcion.Text = fila.Cells["descripcion"].Value.ToString();
            cboCategoria.SelectedValue = fila.Cells["id_categoria"].Value;
            cboTalle.SelectedValue = fila.Cells["id_talle"].Value;
            cboColor.SelectedValue = fila.Cells["id_color"].Value;
            nudPrecioCosto.Value = Convert.ToDecimal(fila.Cells["precio_costo"].Value);
            nudPrecioVenta.Value = Convert.ToDecimal(fila.Cells["precio_venta"].Value);
            nudStock.Value = Convert.ToDecimal(fila.Cells["stock"].Value);
            nudStockMinimo.Value = Convert.ToDecimal(fila.Cells["stock_minimo"].Value);
            chkActivo.Checked = Convert.ToBoolean(fila.Cells["activo"].Value);
        }

        private void LimpiarCampos()
        {
            txtIdProducto.Clear();
            txtCodigoBarra.Clear();
            txtDescripcion.Clear();
            cboCategoria.SelectedIndex = -1;
            cboTalle.SelectedIndex = -1;
            cboColor.SelectedIndex = -1;
            nudPrecioCosto.Value = 0;
            nudPrecioVenta.Value = 0;
            nudStock.Value = 0;
            nudStockMinimo.Value = 0;
            chkActivo.Checked = true;
        }

        // Campos → Producto
        private Producto LeerCampos()
        {
            Producto producto = new Producto();
            producto.IdProducto = modo == Modo.Alta ? 0 : int.Parse(txtIdProducto.Text);
            producto.CodigoBarra = txtCodigoBarra.Text.Trim();   // vacío → NULL en el SP
            producto.Descripcion = txtDescripcion.Text.Trim();
            producto.IdCategoria = (int)cboCategoria.SelectedValue;
            producto.IdTalle = (int)cboTalle.SelectedValue;
            producto.IdColor = (int)cboColor.SelectedValue;
            producto.PrecioCosto = nudPrecioCosto.Value;
            producto.PrecioVenta = nudPrecioVenta.Value;
            producto.Stock = (int)nudStock.Value;
            producto.StockMinimo = (int)nudStockMinimo.Value;
            producto.Activo = chkActivo.Checked;
            return producto;
        }

        // Margen = (venta − costo) / costo × 100
        private void Precios_ValueChanged(object sender, EventArgs e)
        {
            decimal costo = nudPrecioCosto.Value;
            decimal venta = nudPrecioVenta.Value;

            if (costo == 0)
            {
                lblMargen.Text = "Margen: —";
                lblMargen.ForeColor = SystemColors.ControlText;
                return;
            }

            decimal margen = (venta - costo) / costo * 100;
            lblMargen.Text = "Margen: " + margen.ToString("N1") + " %";
            lblMargen.ForeColor = margen < 0 ? Color.Red : SystemColors.ControlText;
        }

        // ================= Validaciones =================

        // Valida campo por campo (corta en el primer error)
        private bool ValidarCampos()
        {
            epValidacion.Clear();

            if (txtDescripcion.Text.Trim() == "")
                return Invalido(txtDescripcion, "La descripción es obligatoria.");
            if (cboCategoria.SelectedValue == null)
                return Invalido(cboCategoria, "Elegí la categoría.");
            if (cboTalle.SelectedValue == null)
                return Invalido(cboTalle, "Elegí el talle.");
            if (cboColor.SelectedValue == null)
                return Invalido(cboColor, "Elegí el color.");
            if (nudPrecioVenta.Value <= 0)
                return Invalido(nudPrecioVenta, "El precio de venta tiene que ser mayor que cero.");

            return true;
        }

        // Marca el campo, avisa y pone el foco (devuelve false)
        private bool Invalido(Control control, string mensaje)
        {
            epValidacion.SetError(control, mensaje);
            Mensajes.Advertencia(mensaje);
            control.Focus();
            return false;
        }

        // ================= Modo y botones =================

        private void SetModo(Modo nuevo)
        {
            modo = nuevo;
            ActualizarControles();
        }

        // Habilita controles según modo y fila
        private void ActualizarControles()
        {
            bool editando = modo != Modo.Consulta;
            bool hayFila = dgvProductos.CurrentRow != null;
            bool filaActiva = hayFila && Convert.ToBoolean(Grilla.Valor(dgvProductos, "activo"));

            grpDatos.Enabled = editando;
            chkActivo.Enabled = modo == Modo.Edicion;   // el alta nace activa
            dgvProductos.Enabled = !editando;
            txtBuscar.Enabled = !editando;
            cboFiltroCategoria.Enabled = !editando;
            chkSoloStockBajo.Enabled = !editando;
            chkVerInactivos.Enabled = !editando;

            btnNuevo.Enabled = !editando;
            btnNuevaVariante.Enabled = !editando && hayFila;
            btnModificar.Enabled = !editando && hayFila;
            btnEliminar.Enabled = !editando && filaActiva;
            btnGuardar.Enabled = editando;
            btnCancelar.Enabled = editando;
            btnListaPrecios.Enabled = !editando;
            btnStockBajo.Enabled = !editando;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            SetModo(Modo.Alta);
            txtCodigoBarra.Focus();
        }

        // Nueva variante: copia el producto sin código ni stock; foco en Talle
        private void btnNuevaVariante_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
                return;

            MostrarFilaActual();          // parte del producto elegido
            txtIdProducto.Clear();
            txtCodigoBarra.Clear();
            nudStock.Value = 0;
            chkActivo.Checked = true;

            SetModo(Modo.Alta);
            cboTalle.Focus();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
                return;

            MostrarFilaActual();   // parte del producto elegido
            SetModo(Modo.Edicion);
            txtDescripcion.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1) Validar
            if (!ValidarCampos())
                return;

            // 2) Venta menor que el costo: avisa pero deja (RN09)
            if (nudPrecioVenta.Value < nudPrecioCosto.Value &&
                !Mensajes.Confirmar("El precio de venta es menor que el costo. ¿Vender por debajo del costo?"))
                return;

            // 3) Alta o modificación
            Producto producto = LeerCampos();
            try
            {
                int id;
                if (modo == Modo.Alta)
                {
                    id = ProductoDatos.Alta(producto);
                }
                else
                {
                    ProductoDatos.Modificar(producto);
                    id = producto.IdProducto;
                }

                // 4) Volver a Consulta y seleccionar el guardado
                SetModo(Modo.Consulta);
                CargarProductos(id);
                if (Grilla.IdSeleccionado(dgvProductos, "id_producto") != id)
                {
                    LimpiarFiltros();
                    CargarProductos(id);
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                // Misma prenda + talle + color
                Invalido(cboTalle, "Ya existe esa prenda en ese talle y color.");
            }
            catch (SqlException ex) when (ex.Number == 2601)
            {
                // Código de barras repetido
                Invalido(txtCodigoBarra, "Ese código de barras ya está asignado a otro producto.");
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        // Descarta lo escrito
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            SetModo(Modo.Consulta);
            MostrarFilaActual();
        }

        // Baja lógica (tiene ventas, no se borra)
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int? id = Grilla.IdSeleccionado(dgvProductos, "id_producto");
            if (id == null)
                return;

            string nombre = Grilla.Valor(dgvProductos, "descripcion") + " (" +
                            Grilla.Valor(dgvProductos, "talle") + ", " +
                            Grilla.Valor(dgvProductos, "color") + ")";
            if (!Mensajes.Confirmar("¿Dar de baja el producto \"" + nombre + "\"?"))
                return;

            try
            {
                ProductoDatos.Baja(id.Value);
                CargarProductos(null);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        // R2 · Lista de precios (según el filtro)
        private void btnListaPrecios_Click(object sender, EventArgs e)
        {
            int? idCategoria = CategoriaFiltro();
            string categoria = idCategoria == null ? "Todas" : cboFiltroCategoria.Text;
            Impresiones.ListaPrecios(this, idCategoria, categoria);
        }

        // R3 · Stock bajo (según el filtro)
        private void btnStockBajo_Click(object sender, EventArgs e)
        {
            int? idCategoria = CategoriaFiltro();
            string categoria = idCategoria == null ? "Todas" : cboFiltroCategoria.Text;
            Impresiones.StockBajo(this, idCategoria, categoria);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ================= Teclado y cierre =================

        // Esc = cancelar/cerrar · Ctrl+N = nuevo · Ctrl+G = guardar
        private void frmProductos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (modo != Modo.Consulta)
                    btnCancelar.PerformClick();
                else
                    Close();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.N)
            {
                btnNuevo.PerformClick();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                btnGuardar.PerformClick();
                e.Handled = true;
            }
        }

        // Edición sin guardar: pregunta antes de cerrar
        private void frmProductos_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (modo != Modo.Consulta && !Mensajes.Confirmar("Hay cambios sin guardar. ¿Cerrar igual?"))
                e.Cancel = true;
        }
    }
}
