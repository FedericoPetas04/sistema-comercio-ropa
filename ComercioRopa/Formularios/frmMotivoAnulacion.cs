using System;
using System.Windows.Forms;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>Pide el motivo antes de anular una venta.</summary>
    public partial class frmMotivoAnulacion : Form
    {
        private const int LargoMinimo = 5;

        /// <summary>Motivo escrito (si devolvió OK).</summary>
        public string Motivo { get; private set; }

        public frmMotivoAnulacion(int idVenta)
        {
            InitializeComponent();
            lblMotivo.Text = "Motivo de la anulación de la venta Nº " + idVenta.ToString("00000000") + " (obligatorio):";
        }

        // Contador (máx. 200)
        private void txtMotivo_TextChanged(object sender, EventArgs e)
        {
            lblCaracteres.Text = txtMotivo.Text.Length + " / " + txtMotivo.MaxLength;
            epValidacion.Clear();
        }

        // Valida y cierra con OK
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string motivo = txtMotivo.Text.Trim();
            if (motivo.Length < LargoMinimo)
            {
                epValidacion.SetError(txtMotivo, "Escribí el motivo.");
                Mensajes.Advertencia("Escribí el motivo de la anulación (al menos " + LargoMinimo + " caracteres).");
                txtMotivo.Focus();
                return;
            }

            Motivo = motivo;
            DialogResult = DialogResult.OK;
        }
    }
}
