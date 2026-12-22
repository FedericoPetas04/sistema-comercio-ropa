using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Entidades;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>Elige un producto activo (Ventas, F4).</summary>
    public partial class frmBuscarProducto : Form
    {
        private bool cargando;   // true = llenando (ignora eventos)

        /// <summary>Id elegido (si devolvió OK).</summary>
        public int IdProductoSeleccionado { get; private set; }

        public frmBuscarProducto()
        {
            InitializeComponent();
        }

        private void frmBuscarProducto_Load(object sender, EventArgs e)
        {
            // Categorías con "(Todas)"
            cargando = true;
            try
            {
                Combos.LlenarConTodas(cboCategoria, AuxiliarDatos.Listar(TablaAuxiliar.Categorias, true), "id_categoria");
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                cargando = false;
            }

            CargarProductos();
        }

        // ================= Búsqueda =================

        // Solo activos. "Solo con stock" se filtra en memoria
        private void CargarProductos()
        {
            cargando = true;
            try
            {
                DataView vista = ProductoDatos.Listar(txtBuscar.Text, Combos.IdElegido(cboCategoria), true).DefaultView;
                vista.RowFilter = chkConStock.Checked ? "stock > 0" : "";
                dgvResultados.DataSource = vista;

                // Sin costo: el VENDEDOR también lo ve
                Grilla.Ocultar(dgvResultados, "id_producto", "codigo_barra", "precio_costo", "stock_minimo",
                               "stock_bajo", "activo", "id_categoria", "id_talle", "id_color");
                Grilla.Columna(dgvResultados, "descripcion", "Descripción", 34);
                Grilla.Columna(dgvResultados, "categoria", "Categoría", 16);
                Grilla.Columna(dgvResultados, "talle", "Talle", 8);
                Grilla.Columna(dgvResultados, "color", "Color", 12);
                Grilla.Columna(dgvResultados, "precio_venta", "Precio", 14, "N2");
                Grilla.Columna(dgvResultados, "stock", "Stock", 9, "N0");
                Grilla.Seleccionar(dgvResultados, "id_producto", null);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                cargando = false;
            }

            int cantidad = dgvResultados.Rows.Count;
            lblCantidad.Text = cantidad == 1 ? "1 producto" : cantidad + " productos";
            btnSeleccionar.Enabled = cantidad > 0;
        }

        // Los 3 filtros: cualquier cambio vuelve a buscar
        private void Filtros_Changed(object sender, EventArgs e)
        {
            if (!cargando)
                CargarProductos();
        }

        // Flecha abajo → pasa a la grilla
        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && dgvResultados.Rows.Count > 0)
            {
                dgvResultados.Focus();
                e.Handled = true;
            }
        }

        // Colores: sin stock = rojo, stock bajo = amarillo
        private void dgvResultados_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvResultados.Rows[e.RowIndex];
            int stock = Convert.ToInt32(fila.Cells["stock"].Value);
            if (stock == 0)
                e.CellStyle.BackColor = Color.Salmon;
            else if (Convert.ToBoolean(fila.Cells["stock_bajo"].Value))
                e.CellStyle.BackColor = Color.Khaki;
        }

        // ================= Elegir =================

        private void dgvResultados_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                Seleccionar();
        }

        // Enter = elegir
        private void dgvResultados_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                Seleccionar();
            }
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            Seleccionar();
        }

        // Guarda el id elegido y cierra con OK
        private void Seleccionar()
        {
            int? id = Grilla.IdSeleccionado(dgvResultados, "id_producto");
            if (id == null)
                return;

            IdProductoSeleccionado = id.Value;
            DialogResult = DialogResult.OK;
        }
    }
}
