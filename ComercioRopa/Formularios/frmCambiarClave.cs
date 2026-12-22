using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>Cambiar mi clave, o el ADMIN resetea la de otro.</summary>
    public partial class frmCambiarClave : Form
    {
        private const int LargoMinimo = 6;

        private readonly int idUsuario;
        private readonly bool reseteo;   // true = lo abrió el ADMIN

        /// <summary>Cambiar mi clave (pide la actual).</summary>
        public frmCambiarClave() : this(Sesion.IdUsuario, Sesion.Usuario, false)
        {
        }

        /// <summary>Resetear la de otro (no pide la actual).</summary>
        public frmCambiarClave(int idUsuario, string usuario) : this(idUsuario, usuario, true)
        {
        }

        private frmCambiarClave(int idUsuario, string usuario, bool reseteo)
        {
            InitializeComponent();
            this.idUsuario = idUsuario;
            this.reseteo = reseteo;

            if (reseteo)
            {
                // Sin "clave actual": la oculta y sube el resto
                Text = "Resetear clave";
                lblInfo.Text = "Clave nueva para el usuario: " + usuario;
                lblClaveActual.Visible = false;
                txtClaveActual.Visible = false;
                int alto = txtClaveNueva.Top - txtClaveActual.Top;
                foreach (Control control in new Control[] { lblClaveNueva, txtClaveNueva, lblConfirmar, txtConfirmar,
                                                            chkMostrarClaves, btnAceptar, btnCancelar })
                    control.Top -= alto;
                ClientSize = new System.Drawing.Size(ClientSize.Width, ClientSize.Height - alto);
            }
            else
            {
                Text = "Cambiar mi clave";
                lblInfo.Text = "Usuario: " + usuario;
            }
        }

        // Ver / ocultar las claves
        private void chkMostrarClaves_CheckedChanged(object sender, EventArgs e)
        {
            bool ocultar = !chkMostrarClaves.Checked;
            txtClaveActual.UseSystemPasswordChar = ocultar;
            txtClaveNueva.UseSystemPasswordChar = ocultar;
            txtConfirmar.UseSystemPasswordChar = ocultar;
        }

        // Valida y guarda
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            epValidacion.Clear();

            if (!reseteo && txtClaveActual.Text == "")
            {
                Invalido(txtClaveActual, "Escribí tu clave actual.");
                return;
            }
            if (txtClaveNueva.Text.Length < LargoMinimo)
            {
                Invalido(txtClaveNueva, "La clave nueva tiene que tener al menos " + LargoMinimo + " caracteres.");
                return;
            }
            if (txtClaveNueva.Text != txtConfirmar.Text)
            {
                Invalido(txtConfirmar, "La confirmación no coincide con la clave nueva.");
                return;
            }
            if (!reseteo && txtClaveNueva.Text == txtClaveActual.Text)
            {
                Invalido(txtClaveNueva, "La clave nueva tiene que ser distinta de la actual.");
                return;
            }

            try
            {
                if (reseteo)
                    UsuarioDatos.ResetearClave(idUsuario, txtClaveNueva.Text);
                else
                    UsuarioDatos.CambiarClave(idUsuario, txtClaveActual.Text, txtClaveNueva.Text);

                Mensajes.Info("La clave se cambió correctamente.");
                DialogResult = DialogResult.OK;   // cierra el form
            }
            catch (SqlException ex) when (ex.Number == 50010)
            {
                txtClaveActual.SelectAll();
                Invalido(txtClaveActual, ex.Message);   // "La clave actual no es correcta."
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        // Marca el campo, avisa y pone el foco
        private void Invalido(Control control, string mensaje)
        {
            epValidacion.SetError(control, mensaje);
            Mensajes.Advertencia(mensaje);
            control.Focus();
        }
    }
}
