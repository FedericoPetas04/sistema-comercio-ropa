using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Entidades;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>Usuarios (solo ADMIN). Sin Eliminar: se desactiva con Activo.</summary>
    public partial class frmUsuarios : Form
    {
        // Modos: mirar, nuevo, modificar
        private enum Modo { Consulta, Alta, Edicion }
        private Modo modo = Modo.Consulta;

        private bool cargando;   // true = llenando (ignora eventos)

        private const int LargoMinimoClave = 6;

        public frmUsuarios()
        {
            InitializeComponent();
        }

        // ================= Carga =================

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            cboRol.Items.AddRange(new object[] { "ADMIN", "VENDEDOR" });   // igual que el CHECK
            CargarUsuarios(null);
            SetModo(Modo.Consulta);
        }

        // Llena la grilla y selecciona ese usuario
        private void CargarUsuarios(int? idSeleccionar)
        {
            cargando = true;
            try
            {
                dgvUsuarios.DataSource = UsuarioDatos.Listar();
                Grilla.Ocultar(dgvUsuarios, "id_usuario");
                Grilla.Columna(dgvUsuarios, "usuario", "Usuario", 20);
                Grilla.Columna(dgvUsuarios, "nombre", "Nombre", 35);
                Grilla.Columna(dgvUsuarios, "rol", "Rol", 15);
                Grilla.Columna(dgvUsuarios, "activo", "Activo", 10);
                Grilla.Columna(dgvUsuarios, "fecha_alta", "Alta", 20);
                dgvUsuarios.Columns["fecha_alta"].DefaultCellStyle.Format = "dd/MM/yyyy";
                Grilla.Seleccionar(dgvUsuarios, "id_usuario", idSeleccionar);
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

        // Muestra el usuario de la fila (CurrentCellChanged)
        private void dgvUsuarios_CurrentCellChanged(object sender, EventArgs e)
        {
            if (cargando || modo != Modo.Consulta)
                return;

            MostrarFilaActual();
            ActualizarControles();
        }

        // ================= Campos =================

        // Fila elegida → campos (la clave nunca se muestra)
        private void MostrarFilaActual()
        {
            epValidacion.Clear();
            txtClave.Clear();
            txtConfirmarClave.Clear();

            DataGridViewRow fila = dgvUsuarios.CurrentRow;
            if (fila == null)
            {
                LimpiarCampos();
                return;
            }

            txtUsuario.Text = fila.Cells["usuario"].Value.ToString();
            txtNombre.Text = fila.Cells["nombre"].Value.ToString();
            cboRol.SelectedItem = fila.Cells["rol"].Value.ToString();
            chkActivo.Checked = Convert.ToBoolean(fila.Cells["activo"].Value);
        }

        private void LimpiarCampos()
        {
            txtUsuario.Clear();
            txtNombre.Clear();
            txtClave.Clear();
            txtConfirmarClave.Clear();
            cboRol.SelectedIndex = -1;
            chkActivo.Checked = true;
        }

        // Campos → Usuario
        private Usuario LeerCampos()
        {
            Usuario usuario = new Usuario();
            usuario.IdUsuario = modo == Modo.Alta ? 0 : Convert.ToInt32(Grilla.Valor(dgvUsuarios, "id_usuario"));
            usuario.NombreUsuario = txtUsuario.Text.Trim();
            usuario.Nombre = txtNombre.Text.Trim();
            usuario.Rol = cboRol.SelectedItem.ToString();
            usuario.Activo = chkActivo.Checked;
            return usuario;
        }

        // ================= Validaciones =================

        private bool ValidarCampos()
        {
            epValidacion.Clear();

            string nombreUsuario = txtUsuario.Text.Trim();
            if (nombreUsuario == "")
                return Invalido(txtUsuario, "El usuario es obligatorio.");
            if (nombreUsuario.Contains(" "))
                return Invalido(txtUsuario, "El usuario no puede tener espacios.");

            if (txtNombre.Text.Trim() == "")
                return Invalido(txtNombre, "El nombre es obligatorio.");

            if (cboRol.SelectedItem == null)
                return Invalido(cboRol, "Elegí el rol (ADMIN o VENDEDOR).");

            // Clave: solo en el alta
            if (modo == Modo.Alta)
            {
                if (txtClave.Text.Length < LargoMinimoClave)
                    return Invalido(txtClave, "La clave tiene que tener al menos " + LargoMinimoClave + " caracteres.");
                if (txtClave.Text != txtConfirmarClave.Text)
                    return Invalido(txtConfirmarClave, "Las dos claves no coinciden.");
            }

            // Nadie se saca el ADMIN a sí mismo
            if (modo == Modo.Edicion && EsUsuarioLogueado())
            {
                if (!chkActivo.Checked)
                    return Invalido(chkActivo, "No podés desactivar tu propio usuario.");
                if (cboRol.SelectedItem.ToString() != "ADMIN")
                    return Invalido(cboRol, "No podés quitarte el rol ADMIN: el sistema podría quedarse sin administradores.");
            }

            return true;
        }

        private bool EsUsuarioLogueado()
        {
            return Grilla.IdSeleccionado(dgvUsuarios, "id_usuario") == Sesion.IdUsuario;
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

        private void ActualizarControles()
        {
            bool editando = modo != Modo.Consulta;
            bool hayFila = dgvUsuarios.CurrentRow != null;
            bool alta = modo == Modo.Alta;

            grpDatos.Enabled = editando;
            txtUsuario.ReadOnly = !alta;            // el login no cambia después del alta
            lblClave.Visible = alta;                // clave solo en el alta
            txtClave.Visible = alta;
            lblConfirmarClave.Visible = alta;
            txtConfirmarClave.Visible = alta;
            lblAyudaClave.Visible = alta;
            chkActivo.Enabled = modo == Modo.Edicion;   // el alta nace activa
            dgvUsuarios.Enabled = !editando;

            btnNuevo.Enabled = !editando;
            btnModificar.Enabled = !editando && hayFila;
            btnGuardar.Enabled = editando;
            btnCancelar.Enabled = editando;
            btnResetearClave.Enabled = !editando && hayFila;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            cboRol.SelectedItem = "VENDEDOR";   // lo más común
            SetModo(Modo.Alta);
            txtUsuario.Focus();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
                return;

            MostrarFilaActual();
            SetModo(Modo.Edicion);
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            Usuario usuario = LeerCampos();
            bool esElLogueado = modo == Modo.Edicion && EsUsuarioLogueado();
            try
            {
                int id;
                if (modo == Modo.Alta)
                {
                    id = UsuarioDatos.Alta(usuario, txtClave.Text);
                }
                else
                {
                    UsuarioDatos.Modificar(usuario);
                    id = usuario.IdUsuario;
                }

                SetModo(Modo.Consulta);
                CargarUsuarios(id);

                // Si se editó a sí mismo: actualiza la sesión
                if (esElLogueado && dgvUsuarios.CurrentRow != null)
                    Sesion.Iniciar(((DataRowView)dgvUsuarios.CurrentRow.DataBoundItem).Row);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                Invalido(txtUsuario, "Ya existe un usuario con ese nombre.");
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            SetModo(Modo.Consulta);
            MostrarFilaActual();
        }

        // Resetear clave (sin pedir la anterior)
        private void btnResetearClave_Click(object sender, EventArgs e)
        {
            int? id = Grilla.IdSeleccionado(dgvUsuarios, "id_usuario");
            if (id == null)
                return;

            string nombreUsuario = Grilla.Valor(dgvUsuarios, "usuario").ToString();
            using (frmCambiarClave f = new frmCambiarClave(id.Value, nombreUsuario))
            {
                f.ShowDialog(this);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ================= Teclado y cierre =================

        // Esc = cancelar/cerrar · Ctrl+N = nuevo · Ctrl+G = guardar
        private void frmUsuarios_KeyDown(object sender, KeyEventArgs e)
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

        private void frmUsuarios_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (modo != Modo.Consulta && !Mensajes.Confirmar("Hay cambios sin guardar. ¿Cerrar igual?"))
                e.Cancel = true;
        }
    }
}
