using System;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>A · Login. OK = entró; Cancel = salió.</summary>
    public partial class frmLogin : Form
    {
        // Intentos antes de cerrar
        private const int MaxIntentos = 3;
        private int intentos = 0;

        public frmLogin()
        {
            InitializeComponent();
        }

        // Nombre del comercio (App.config)
        private void frmLogin_Load(object sender, EventArgs e)
        {
            string nombre = ConfigurationManager.AppSettings["NombreComercio"];
            if (!string.IsNullOrWhiteSpace(nombre))
                lblTitulo.Text = nombre;
        }

        // Ver / ocultar la clave
        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
        }

        // Al escribir se borra el error
        private void Campos_TextChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            // 1) Campos obligatorios
            if (usuario == "")
            {
                lblMensaje.Text = "Ingresá el usuario.";
                txtUsuario.Focus();
                return;
            }
            if (clave == "")
            {
                lblMensaje.Text = "Ingresá la clave.";
                txtClave.Focus();
                return;
            }

            // 2) El SP compara la clave (hash + salt)
            DataTable resultado;
            try
            {
                resultado = UsuarioDatos.Login(usuario, clave);
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
                return;
            }

            // 3) Correcto: guarda la sesión y cierra con OK
            if (resultado.Rows.Count == 1)
            {
                Sesion.Iniciar(resultado.Rows[0]);
                DialogResult = DialogResult.OK;
                return;
            }

            // 4) Incorrecto: cuenta el intento (al 3.º cierra)
            intentos++;
            if (intentos >= MaxIntentos)
            {
                Mensajes.Advertencia("Se superó la cantidad de intentos permitidos. El sistema se va a cerrar.");
                DialogResult = DialogResult.Cancel;
                return;
            }

            // Ojo: borrar la clave ANTES del mensaje (si no, lo limpia)
            txtClave.Clear();
            lblMensaje.Text = "Usuario o clave incorrectos (intento " + intentos + " de " + MaxIntentos + ").";
            txtClave.Focus();
        }
    }
}
