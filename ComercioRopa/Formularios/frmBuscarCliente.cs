using System;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>Elige un cliente activo (Ventas y Consulta de ventas).</summary>
    public partial class frmBuscarCliente : Form
    {
        private bool cargando;   // true = llenando (ignora eventos)

        /// <summary>Id elegido (si devolvió OK).</summary>
        public int IdClienteSeleccionado { get; private set; }

        /// <summary>Nombre del elegido.</summary>
        public string RazonSocialSeleccionada { get; private set; }

        public frmBuscarCliente()
        {
            InitializeComponent();
        }

        private void frmBuscarCliente_Load(object sender, EventArgs e)
        {
            CargarClientes(null);
        }

        // ================= Búsqueda =================

        // Solo activos (a un inactivo no se le vende)
        private void CargarClientes(int? idSeleccionar)
        {
            cargando = true;
            try
            {
                dgvResultados.DataSource = ClienteDatos.Listar(txtBuscar.Text, true);
                Grilla.Ocultar(dgvResultados, "id_cliente", "id_condicion", "telefono", "email", "direccion", "activo");
                Grilla.Columna(dgvResultados, "razon_social", "Razón social", 50);
                Grilla.Columna(dgvResultados, "cuit_dni", "CUIT/DNI", 20);
                Grilla.Columna(dgvResultados, "condicion_iva", "Condición IVA", 30);
                Grilla.Seleccionar(dgvResultados, "id_cliente", idSeleccionar);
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
            lblCantidad.Text = cantidad == 1 ? "1 cliente" : cantidad + " clientes";
            btnSeleccionar.Enabled = cantidad > 0;
        }

        // Busca mientras se escribe
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (!cargando)
                CargarClientes(null);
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

        // ================= Elegir =================

        // Doble clic = elegir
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

        // Guarda el elegido y cierra con OK
        private void Seleccionar()
        {
            int? id = Grilla.IdSeleccionado(dgvResultados, "id_cliente");
            if (id == null)
                return;

            IdClienteSeleccionado = id.Value;
            RazonSocialSeleccionada = Grilla.Valor(dgvResultados, "razon_social").ToString();
            DialogResult = DialogResult.OK;   // cierra el form
        }

        // Cliente nuevo: abre Clientes en Alta y lo selecciona
        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            using (frmClientes f = new frmClientes(true))
            {
                f.ShowDialog(this);
                if (f.UltimoIdGuardado == null)
                    return;

                cargando = true;     // borra la búsqueda sin recargar
                txtBuscar.Clear();
                cargando = false;
                CargarClientes(f.UltimoIdGuardado);
                dgvResultados.Focus();
            }
        }
    }
}
