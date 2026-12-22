using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Entidades;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>C · ABM de clientes. Baja y reactivación: solo ADMIN.</summary>
    public partial class frmClientes : Form
    {
        // Modos: mirar, nuevo, modificar
        private enum Modo { Consulta, Alta, Edicion }
        private Modo modo = Modo.Consulta;

        private bool cargando;   // true = llenando (ignora eventos)

        // Id 1 = CONSUMIDOR FINAL (cliente y condición IVA)
        private const int IdConsumidorFinal = 1;
        private const int IdCondicionConsumidorFinal = 1;

        // true = solo para dar de alta (desde el buscador)
        private readonly bool soloAlta;

        /// <summary>Id del último guardado (o null).</summary>
        public int? UltimoIdGuardado { get; private set; }

        public frmClientes() : this(false)
        {
        }

        /// <param name="soloAlta">true = abre en Alta y cierra al guardar.</param>
        public frmClientes(bool soloAlta)
        {
            InitializeComponent();
            this.soloAlta = soloAlta;
        }

        // ================= Carga =================

        private void frmClientes_Load(object sender, EventArgs e)
        {
            // Combo IVA: muestra el texto, guarda el id
            try
            {
                cboCondicionIva.DisplayMember = "descripcion";
                cboCondicionIva.ValueMember = "id_condicion";
                cboCondicionIva.DataSource = AuxiliarDatos.CondicionesIva();
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }

            CargarClientes(null);
            SetModo(Modo.Consulta);

            // Desde el buscador: arranca en Alta (PerformClick no anda en Load)
            if (soloAlta)
            {
                btnNuevo_Click(btnNuevo, EventArgs.Empty);
                ActiveControl = txtRazonSocial;   // Focus() no anda antes de mostrarse
            }
        }

        // Llena la grilla y selecciona ese cliente
        private void CargarClientes(int? idSeleccionar)
        {
            cargando = true;
            try
            {
                dgvClientes.DataSource = ClienteDatos.Listar(txtBuscar.Text, !chkVerInactivos.Checked);
                FormatearGrilla();
                Grilla.Seleccionar(dgvClientes, "id_cliente", idSeleccionar);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                cargando = false;
            }

            int cantidad = dgvClientes.Rows.Count;
            lblCantidad.Text = cantidad == 1 ? "1 cliente" : cantidad + " clientes";

            MostrarFilaActual();
            ActualizarControles();
        }

        // Títulos y anchos (ids y dirección ocultos)
        private void FormatearGrilla()
        {
            Grilla.Ocultar(dgvClientes, "id_cliente", "id_condicion", "direccion");
            Grilla.Columna(dgvClientes, "razon_social", "Razón social", 26);
            Grilla.Columna(dgvClientes, "cuit_dni", "CUIT/DNI", 12);
            Grilla.Columna(dgvClientes, "condicion_iva", "Condición IVA", 23);
            Grilla.Columna(dgvClientes, "telefono", "Teléfono", 13);
            Grilla.Columna(dgvClientes, "email", "Email", 21);
            Grilla.Columna(dgvClientes, "activo", "Activo", 6);
        }

        // Busca mientras se escribe
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (cargando)
                return;

            CargarClientes(null);
        }

        // Ver / ocultar dados de baja
        private void chkVerInactivos_CheckedChanged(object sender, EventArgs e)
        {
            CargarClientes(Grilla.IdSeleccionado(dgvClientes, "id_cliente"));
        }

        // Muestra el cliente de la fila. Ojo: CurrentCellChanged, no SelectionChanged
        private void dgvClientes_CurrentCellChanged(object sender, EventArgs e)
        {
            if (cargando || modo != Modo.Consulta)
                return;

            MostrarFilaActual();
            ActualizarControles();
        }

        // ================= Campos =================

        // Fila elegida → campos
        private void MostrarFilaActual()
        {
            epValidacion.Clear();

            DataGridViewRow fila = dgvClientes.CurrentRow;
            if (fila == null)
            {
                LimpiarCampos();
                return;
            }

            txtIdCliente.Text = fila.Cells["id_cliente"].Value.ToString();
            txtRazonSocial.Text = fila.Cells["razon_social"].Value.ToString();
            txtCuitDni.Text = fila.Cells["cuit_dni"].Value.ToString();
            cboCondicionIva.SelectedValue = fila.Cells["id_condicion"].Value;
            txtTelefono.Text = fila.Cells["telefono"].Value.ToString();
            txtEmail.Text = fila.Cells["email"].Value.ToString();
            txtDireccion.Text = fila.Cells["direccion"].Value.ToString();
            chkActivo.Checked = Convert.ToBoolean(fila.Cells["activo"].Value);
        }

        private void LimpiarCampos()
        {
            txtIdCliente.Clear();
            txtRazonSocial.Clear();
            txtCuitDni.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            chkActivo.Checked = true;
        }

        // Campos → Cliente (vacío = NULL)
        private Cliente LeerCampos()
        {
            Cliente cliente = new Cliente();
            cliente.IdCliente = modo == Modo.Alta ? 0 : int.Parse(txtIdCliente.Text);
            cliente.RazonSocial = txtRazonSocial.Text.Trim();
            cliente.CuitDni = txtCuitDni.Text.Trim();
            cliente.IdCondicion = (int)cboCondicionIva.SelectedValue;
            cliente.Telefono = txtTelefono.Text.Trim();
            cliente.Email = txtEmail.Text.Trim();
            cliente.Direccion = txtDireccion.Text.Trim();
            cliente.Activo = chkActivo.Checked;
            return cliente;
        }

        // CUIT/DNI: solo números
        private void txtCuitDni_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        // ================= Validaciones =================

        // Valida campo por campo (corta en el primer error)
        private bool ValidarCampos()
        {
            epValidacion.Clear();

            if (txtRazonSocial.Text.Trim() == "")
                return Invalido(txtRazonSocial, "La razón social es obligatoria.");

            if (!Validar.CuitDni(txtCuitDni.Text))
                return Invalido(txtCuitDni, "El CUIT tiene que tener 11 dígitos y el DNI 7 u 8 (sin guiones ni puntos).");

            if (cboCondicionIva.SelectedValue == null)
                return Invalido(cboCondicionIva, "Elegí la condición frente al IVA.");

            if (!Validar.Email(txtEmail.Text))
                return Invalido(txtEmail, "El email no tiene un formato válido.");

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

        // Habilita controles según modo, fila y rol
        private void ActualizarControles()
        {
            bool editando = modo != Modo.Consulta;
            bool hayFila = dgvClientes.CurrentRow != null;
            int? id = Grilla.IdSeleccionado(dgvClientes, "id_cliente");
            bool filaActiva = hayFila && Convert.ToBoolean(Grilla.Valor(dgvClientes, "activo"));

            grpDatos.Enabled = editando;
            // Activo: mismo permiso que Eliminar (el alta nace activa)
            chkActivo.Enabled = modo == Modo.Edicion && Sesion.EsAdmin && id != IdConsumidorFinal;
            dgvClientes.Enabled = !editando;
            txtBuscar.Enabled = !editando;
            chkVerInactivos.Enabled = !editando;

            btnNuevo.Enabled = !editando;
            btnModificar.Enabled = !editando && hayFila;
            // Eliminar: solo ADMIN, activo y no CONSUMIDOR FINAL
            btnEliminar.Enabled = !editando && filaActiva && Sesion.EsAdmin && id != IdConsumidorFinal;
            btnGuardar.Enabled = editando;
            btnCancelar.Enabled = editando;
            btnImprimir.Enabled = !editando;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            cboCondicionIva.SelectedValue = IdCondicionConsumidorFinal;   // valor por defecto
            SetModo(Modo.Alta);
            txtRazonSocial.Focus();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
                return;

            MostrarFilaActual();   // parte del cliente elegido
            SetModo(Modo.Edicion);
            txtRazonSocial.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1) Validar
            if (!ValidarCampos())
                return;

            // 2) Alta o modificación
            Cliente cliente = LeerCampos();
            try
            {
                int id;
                if (modo == Modo.Alta)
                {
                    id = ClienteDatos.Alta(cliente);
                }
                else
                {
                    ClienteDatos.Modificar(cliente);
                    id = cliente.IdCliente;
                }
                UltimoIdGuardado = id;

                // Desde el buscador: vuelve con el cliente nuevo
                if (soloAlta)
                {
                    SetModo(Modo.Consulta);
                    DialogResult = DialogResult.OK;   // cierra el form
                    return;
                }

                // 3) Volver a Consulta y seleccionar el guardado
                SetModo(Modo.Consulta);
                CargarClientes(id);
                if (Grilla.IdSeleccionado(dgvClientes, "id_cliente") != id)
                {
                    cargando = true;      // sin recargar dos veces
                    txtBuscar.Clear();
                    cargando = false;
                    CargarClientes(id);
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Duplicado = CUIT/DNI repetido
                Invalido(txtCuitDni, "Ya existe un cliente con ese CUIT/DNI.");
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

        // Baja lógica (se reactiva desde Modificar)
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int? id = Grilla.IdSeleccionado(dgvClientes, "id_cliente");
            if (id == null)
                return;

            string nombre = Grilla.Valor(dgvClientes, "razon_social").ToString();
            if (!Mensajes.Confirmar("¿Dar de baja al cliente \"" + nombre + "\"?"))
                return;

            try
            {
                ClienteDatos.Baja(id.Value);   // CONSUMIDOR FINAL → error 50020
                CargarClientes(null);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        // R1 · Listado de clientes
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            Impresiones.ListadoClientes(this);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ================= Teclado y cierre =================

        // Esc = cancelar/cerrar · Ctrl+N = nuevo · Ctrl+G = guardar
        private void frmClientes_KeyDown(object sender, KeyEventArgs e)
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
        private void frmClientes_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (modo != Modo.Consulta && !Mensajes.Confirmar("Hay cambios sin guardar. ¿Cerrar igual?"))
                e.Cancel = true;
        }
    }
}
