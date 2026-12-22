using System;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using ComercioRopa.Datos;
using ComercioRopa.Entidades;
using ComercioRopa.Utilidades;

namespace ComercioRopa.Formularios
{
    /// <summary>B · Menú principal: resumen del día y permisos por rol.</summary>
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // ================= Carga y datos de la sesión =================

        // Al abrir: usuario, base y reloj
        private void frmMain_Load(object sender, EventArgs e)
        {
            MostrarSesion();
            tslBaseDatos.Text = "BD: " + Conexion.Descripcion();
            ActualizarReloj();
            tmrReloj.Start();
        }

        // Al volver al menú: refresca resumen y sesión
        private void frmMain_Activated(object sender, EventArgs e)
        {
            if (Sesion.EstaIniciada)
                MostrarSesion();
            CargarResumen();
        }

        // Usuario logueado y permisos
        private void MostrarSesion()
        {
            tslUsuario.Text = "Usuario: " + Sesion.Usuario + " (" + Sesion.Rol + ")";
            lblBienvenida.Text = "Hola, " + Sesion.Nombre;
            AplicarPermisos();
        }

        // VENDEDOR: sin backup, tablas auxiliares ni usuarios
        private void AplicarPermisos()
        {
            bool admin = Sesion.EsAdmin;

            tsmBackup.Visible = admin;
            tssMaestros.Visible = admin;
            tsmCategorias.Visible = admin;
            tsmTalles.Visible = admin;
            tsmColores.Visible = admin;
            tsmMetodosPago.Visible = admin;
            tsmUsuarios.Visible = admin;
        }

        // Tarjetas: ventas de hoy, total y stock bajo
        private void CargarResumen()
        {
            try
            {
                DataRow resumen = SistemaDatos.ResumenDelDia();
                int stockBajo = Convert.ToInt32(resumen["productos_stock_bajo"]);

                lblVentasHoy.Text = Convert.ToInt32(resumen["ventas_hoy"]).ToString();
                lblTotalHoy.Text = Convert.ToDecimal(resumen["total_hoy"]).ToString("C2");
                lnkStockBajo.Text = stockBajo == 1 ? "1 producto" : stockBajo + " productos";
            }
            catch (Exception)
            {
                // Sin MessageBox acá (Activated haría un bucle)
                lblVentasHoy.Text = "—";
                lblTotalHoy.Text = "—";
                lnkStockBajo.Text = "—";
            }
        }

        // ================= Reloj de la barra de estado =================

        private void tmrReloj_Tick(object sender, EventArgs e)
        {
            ActualizarReloj();
        }

        private void ActualizarReloj()
        {
            tslFechaHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // ================= Menú Archivo =================

        // Cerrar sesión: pide otro login sin salir
        private void tsmCambiarUsuario_Click(object sender, EventArgs e)
        {
            Hide();
            Sesion.Cerrar();

            using (frmLogin login = new frmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    // Canceló o 3 fallos: sale
                    Application.Exit();
                    return;
                }
            }

            // Otro usuario: actualiza barra y permisos
            MostrarSesion();
            Show();
        }

        // Backup (solo ADMIN). Carpeta en App.config
        private void tsmBackup_Click(object sender, EventArgs e)
        {
            if (!Mensajes.Confirmar("¿Generar un backup completo de la base de datos?"))
                return;

            string carpeta = ConfigurationManager.AppSettings["CarpetaBackup"];
            try
            {
                Cursor = Cursors.WaitCursor;
                string archivo = SistemaDatos.Backup(carpeta);
                Cursor = Cursors.Default;
                Mensajes.Info("Backup generado correctamente:\n" + archivo);
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                Mensajes.MostrarError(ex);
            }
        }

        private void tsmSalir_Click(object sender, EventArgs e)
        {
            Close();   // la confirmación la pide FormClosing
        }

        // Confirmar al salir (solo si cierra el usuario)
        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !Mensajes.Confirmar("¿Salir del sistema?"))
                e.Cancel = true;
        }

        // ================= Menú Maestros =================
        // (también los usan los botones de acceso)

        private void tsmClientes_Click(object sender, EventArgs e)
        {
            using (frmClientes f = new frmClientes())
            {
                f.ShowDialog(this);
            }
        }

        private void tsmProductos_Click(object sender, EventArgs e)
        {
            using (frmProductos f = new frmProductos())
            {
                f.ShowDialog(this);
            }
        }

        private void tsmCategorias_Click(object sender, EventArgs e)
        {
            AbrirTablaAuxiliar(TablaAuxiliar.Categorias);
        }

        private void tsmTalles_Click(object sender, EventArgs e)
        {
            AbrirTablaAuxiliar(TablaAuxiliar.Talles);
        }

        private void tsmColores_Click(object sender, EventArgs e)
        {
            AbrirTablaAuxiliar(TablaAuxiliar.Colores);
        }

        private void tsmMetodosPago_Click(object sender, EventArgs e)
        {
            AbrirTablaAuxiliar(TablaAuxiliar.MetodosPago);
        }

        // Un form para las 4 tablas
        private void AbrirTablaAuxiliar(TablaAuxiliar tabla)
        {
            using (frmTablasAuxiliares f = new frmTablasAuxiliares(tabla))
            {
                f.ShowDialog(this);
            }
        }

        // ================= Menú Ventas =================
        // (también los usan los botones de acceso)

        // E · Punto de venta (F9)
        private void tsmNuevaVenta_Click(object sender, EventArgs e)
        {
            using (frmVentas f = new frmVentas())
            {
                f.ShowDialog(this);
            }
        }

        // E · Consultar, reimprimir y anular
        private void tsmConsultarVentas_Click(object sender, EventArgs e)
        {
            using (frmConsultaVentas f = new frmConsultaVentas())
            {
                f.ShowDialog(this);
            }
        }

        // ================= Menú Reportes =================

        // Centro de reportes
        private void tsmCentroReportes_Click(object sender, EventArgs e)
        {
            using (frmReportes f = new frmReportes())
            {
                f.ShowDialog(this);
            }
        }

        private void tsmListadoClientes_Click(object sender, EventArgs e)
        {
            Impresiones.ListadoClientes(this);
        }

        private void tsmListaPrecios_Click(object sender, EventArgs e)
        {
            Impresiones.ListaPrecios(this, null, "Todas");
        }

        // Stock bajo de todas las categorías
        private void tsmStockBajo_Click(object sender, EventArgs e)
        {
            Impresiones.StockBajo(this, null, "Todas");
        }

        // La tarjeta abre el mismo reporte
        private void lnkStockBajo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Impresiones.StockBajo(this, null, "Todas");
        }

        // ================= Menú Administración =================

        // Usuarios (solo ADMIN)
        private void tsmUsuarios_Click(object sender, EventArgs e)
        {
            using (frmUsuarios f = new frmUsuarios())
            {
                f.ShowDialog(this);
            }
        }

        // Cambiar mi clave
        private void tsmCambiarClave_Click(object sender, EventArgs e)
        {
            using (frmCambiarClave f = new frmCambiarClave())
            {
                f.ShowDialog(this);
            }
        }

        // ================= Menú Ayuda =================

        private void tsmAcercaDe_Click(object sender, EventArgs e)
        {
            Mensajes.Info("Comercio - Tienda de ropa\n" +
                          "Proyecto final de Programación I\n\n" +
                          "C# WinForms (.NET Framework 4.8) + SQL Server Express\n" +
                          "Base de datos: " + Conexion.Descripcion());
        }
    }
}
