using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Formularios;
using ComercioRopa.Utilidades;

namespace ComercioRopa
{
    internal static class Program
    {
        /// <summary>Arranque del programa.</summary>
        [STAThread]
        static void Main()
        {
            // Formato argentino: $ 12.000,00 · 21/11/2026
            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-AR");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Sin SQL Server: avisa y sale
            try
            {
                Conexion.Probar();
            }
            catch (Exception ex)
            {
                Mensajes.MostrarError(ex);
                return;
            }

            // A · Login (cancelar o 3 fallos = salir)
            using (frmLogin login = new frmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }

            // B · Menú principal
            Application.Run(new frmMain());
        }
    }
}
