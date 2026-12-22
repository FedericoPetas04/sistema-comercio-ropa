namespace ComercioRopa.Formularios
{
    partial class frmMain
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mnuPrincipal = new System.Windows.Forms.MenuStrip();
            this.tsmArchivo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmCambiarUsuario = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmBackup = new System.Windows.Forms.ToolStripMenuItem();
            this.tssArchivo = new System.Windows.Forms.ToolStripSeparator();
            this.tsmSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmMaestros = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmClientes = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmProductos = new System.Windows.Forms.ToolStripMenuItem();
            this.tssMaestros = new System.Windows.Forms.ToolStripSeparator();
            this.tsmCategorias = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmTalles = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmColores = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmMetodosPago = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmVentas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmNuevaVenta = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmConsultarVentas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmCentroReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.tssReportes = new System.Windows.Forms.ToolStripSeparator();
            this.tsmListadoClientes = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmListaPrecios = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmStockBajo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmAdministracion = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmUsuarios = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmCambiarClave = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmAyuda = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmAcercaDe = new System.Windows.Forms.ToolStripMenuItem();
            this.tsAccesos = new System.Windows.Forms.ToolStrip();
            this.tsbClientes = new System.Windows.Forms.ToolStripButton();
            this.tsbProductos = new System.Windows.Forms.ToolStripButton();
            this.tssAccesos1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbNuevaVenta = new System.Windows.Forms.ToolStripButton();
            this.tsbConsultarVentas = new System.Windows.Forms.ToolStripButton();
            this.tssAccesos2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbListaPrecios = new System.Windows.Forms.ToolStripButton();
            this.tsbSalir = new System.Windows.Forms.ToolStripButton();
            this.ssEstado = new System.Windows.Forms.StatusStrip();
            this.tslUsuario = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslBaseDatos = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslFechaHora = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblResumen = new System.Windows.Forms.Label();
            this.pnlTarjetaVentas = new System.Windows.Forms.Panel();
            this.lblVentasHoyTitulo = new System.Windows.Forms.Label();
            this.lblVentasHoy = new System.Windows.Forms.Label();
            this.pnlTarjetaTotal = new System.Windows.Forms.Panel();
            this.lblTotalHoyTitulo = new System.Windows.Forms.Label();
            this.lblTotalHoy = new System.Windows.Forms.Label();
            this.pnlTarjetaStock = new System.Windows.Forms.Panel();
            this.lblStockBajoTitulo = new System.Windows.Forms.Label();
            this.lnkStockBajo = new System.Windows.Forms.LinkLabel();
            this.tmrReloj = new System.Windows.Forms.Timer(this.components);
            this.mnuPrincipal.SuspendLayout();
            this.tsAccesos.SuspendLayout();
            this.ssEstado.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.pnlTarjetaVentas.SuspendLayout();
            this.pnlTarjetaTotal.SuspendLayout();
            this.pnlTarjetaStock.SuspendLayout();
            this.SuspendLayout();
            //
            // mnuPrincipal
            //
            this.mnuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmArchivo,
            this.tsmMaestros,
            this.tsmVentas,
            this.tsmReportes,
            this.tsmAdministracion,
            this.tsmAyuda});
            this.mnuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.mnuPrincipal.Name = "mnuPrincipal";
            this.mnuPrincipal.Size = new System.Drawing.Size(1024, 24);
            this.mnuPrincipal.TabIndex = 0;
            //
            // tsmArchivo
            //
            this.tsmArchivo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmCambiarUsuario,
            this.tsmBackup,
            this.tssArchivo,
            this.tsmSalir});
            this.tsmArchivo.Name = "tsmArchivo";
            this.tsmArchivo.Size = new System.Drawing.Size(60, 20);
            this.tsmArchivo.Text = "&Archivo";
            //
            // tsmCambiarUsuario
            //
            this.tsmCambiarUsuario.Name = "tsmCambiarUsuario";
            this.tsmCambiarUsuario.Size = new System.Drawing.Size(200, 22);
            this.tsmCambiarUsuario.Text = "&Cambiar usuario...";
            this.tsmCambiarUsuario.Click += new System.EventHandler(this.tsmCambiarUsuario_Click);
            //
            // tsmBackup
            //
            this.tsmBackup.Name = "tsmBackup";
            this.tsmBackup.Size = new System.Drawing.Size(200, 22);
            this.tsmBackup.Text = "&Backup de la base...";
            this.tsmBackup.Click += new System.EventHandler(this.tsmBackup_Click);
            //
            // tssArchivo
            //
            this.tssArchivo.Name = "tssArchivo";
            this.tssArchivo.Size = new System.Drawing.Size(197, 6);
            //
            // tsmSalir
            //
            this.tsmSalir.Name = "tsmSalir";
            this.tsmSalir.Size = new System.Drawing.Size(200, 22);
            this.tsmSalir.Text = "&Salir";
            this.tsmSalir.Click += new System.EventHandler(this.tsmSalir_Click);
            //
            // tsmMaestros
            //
            this.tsmMaestros.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmClientes,
            this.tsmProductos,
            this.tssMaestros,
            this.tsmCategorias,
            this.tsmTalles,
            this.tsmColores,
            this.tsmMetodosPago});
            this.tsmMaestros.Name = "tsmMaestros";
            this.tsmMaestros.Size = new System.Drawing.Size(67, 20);
            this.tsmMaestros.Text = "&Maestros";
            //
            // tsmClientes
            //
            this.tsmClientes.Name = "tsmClientes";
            this.tsmClientes.Size = new System.Drawing.Size(180, 22);
            this.tsmClientes.Text = "&Clientes";
            this.tsmClientes.Click += new System.EventHandler(this.tsmClientes_Click);
            //
            // tsmProductos
            //
            this.tsmProductos.Name = "tsmProductos";
            this.tsmProductos.Size = new System.Drawing.Size(180, 22);
            this.tsmProductos.Text = "&Productos";
            this.tsmProductos.Click += new System.EventHandler(this.tsmProductos_Click);
            //
            // tssMaestros
            //
            this.tssMaestros.Name = "tssMaestros";
            this.tssMaestros.Size = new System.Drawing.Size(177, 6);
            //
            // tsmCategorias
            //
            this.tsmCategorias.Name = "tsmCategorias";
            this.tsmCategorias.Size = new System.Drawing.Size(180, 22);
            this.tsmCategorias.Text = "Ca&tegorías";
            this.tsmCategorias.Click += new System.EventHandler(this.tsmCategorias_Click);
            //
            // tsmTalles
            //
            this.tsmTalles.Name = "tsmTalles";
            this.tsmTalles.Size = new System.Drawing.Size(180, 22);
            this.tsmTalles.Text = "&Talles";
            this.tsmTalles.Click += new System.EventHandler(this.tsmTalles_Click);
            //
            // tsmColores
            //
            this.tsmColores.Name = "tsmColores";
            this.tsmColores.Size = new System.Drawing.Size(180, 22);
            this.tsmColores.Text = "C&olores";
            this.tsmColores.Click += new System.EventHandler(this.tsmColores_Click);
            //
            // tsmMetodosPago
            //
            this.tsmMetodosPago.Name = "tsmMetodosPago";
            this.tsmMetodosPago.Size = new System.Drawing.Size(180, 22);
            this.tsmMetodosPago.Text = "&Métodos de pago";
            this.tsmMetodosPago.Click += new System.EventHandler(this.tsmMetodosPago_Click);
            //
            // tsmVentas
            //
            this.tsmVentas.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmNuevaVenta,
            this.tsmConsultarVentas});
            this.tsmVentas.Name = "tsmVentas";
            this.tsmVentas.Size = new System.Drawing.Size(53, 20);
            this.tsmVentas.Text = "&Ventas";
            //
            // tsmNuevaVenta
            //
            this.tsmNuevaVenta.Name = "tsmNuevaVenta";
            this.tsmNuevaVenta.ShortcutKeys = System.Windows.Forms.Keys.F9;
            this.tsmNuevaVenta.Size = new System.Drawing.Size(200, 22);
            this.tsmNuevaVenta.Text = "&Nueva venta";
            this.tsmNuevaVenta.Click += new System.EventHandler(this.tsmNuevaVenta_Click);
            //
            // tsmConsultarVentas
            //
            this.tsmConsultarVentas.Name = "tsmConsultarVentas";
            this.tsmConsultarVentas.Size = new System.Drawing.Size(200, 22);
            this.tsmConsultarVentas.Text = "&Consultar ventas";
            this.tsmConsultarVentas.Click += new System.EventHandler(this.tsmConsultarVentas_Click);
            //
            // tsmReportes
            //
            this.tsmReportes.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmCentroReportes,
            this.tssReportes,
            this.tsmListadoClientes,
            this.tsmListaPrecios,
            this.tsmStockBajo});
            this.tsmReportes.Name = "tsmReportes";
            this.tsmReportes.Size = new System.Drawing.Size(65, 20);
            this.tsmReportes.Text = "&Reportes";
            //
            // tsmCentroReportes
            //
            this.tsmCentroReportes.Name = "tsmCentroReportes";
            this.tsmCentroReportes.Size = new System.Drawing.Size(200, 22);
            this.tsmCentroReportes.Text = "Centro de reportes...";
            this.tsmCentroReportes.Click += new System.EventHandler(this.tsmCentroReportes_Click);
            //
            // tssReportes
            //
            this.tssReportes.Name = "tssReportes";
            this.tssReportes.Size = new System.Drawing.Size(197, 6);
            //
            // tsmListadoClientes
            //
            this.tsmListadoClientes.Name = "tsmListadoClientes";
            this.tsmListadoClientes.Size = new System.Drawing.Size(200, 22);
            this.tsmListadoClientes.Text = "Listado de &clientes";
            this.tsmListadoClientes.Click += new System.EventHandler(this.tsmListadoClientes_Click);
            //
            // tsmListaPrecios
            //
            this.tsmListaPrecios.Name = "tsmListaPrecios";
            this.tsmListaPrecios.Size = new System.Drawing.Size(200, 22);
            this.tsmListaPrecios.Text = "&Lista de precios";
            this.tsmListaPrecios.Click += new System.EventHandler(this.tsmListaPrecios_Click);
            //
            // tsmStockBajo
            //
            this.tsmStockBajo.Name = "tsmStockBajo";
            this.tsmStockBajo.Size = new System.Drawing.Size(200, 22);
            this.tsmStockBajo.Text = "&Stock bajo";
            this.tsmStockBajo.Click += new System.EventHandler(this.tsmStockBajo_Click);
            //
            // tsmAdministracion
            //
            this.tsmAdministracion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmUsuarios,
            this.tsmCambiarClave});
            this.tsmAdministracion.Name = "tsmAdministracion";
            this.tsmAdministracion.Size = new System.Drawing.Size(100, 20);
            this.tsmAdministracion.Text = "A&dministración";
            //
            // tsmUsuarios
            //
            this.tsmUsuarios.Name = "tsmUsuarios";
            this.tsmUsuarios.Size = new System.Drawing.Size(180, 22);
            this.tsmUsuarios.Text = "&Usuarios";
            this.tsmUsuarios.Click += new System.EventHandler(this.tsmUsuarios_Click);
            //
            // tsmCambiarClave
            //
            this.tsmCambiarClave.Name = "tsmCambiarClave";
            this.tsmCambiarClave.Size = new System.Drawing.Size(180, 22);
            this.tsmCambiarClave.Text = "&Cambiar mi clave";
            this.tsmCambiarClave.Click += new System.EventHandler(this.tsmCambiarClave_Click);
            //
            // tsmAyuda
            //
            this.tsmAyuda.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmAcercaDe});
            this.tsmAyuda.Name = "tsmAyuda";
            this.tsmAyuda.Size = new System.Drawing.Size(53, 20);
            this.tsmAyuda.Text = "Ay&uda";
            //
            // tsmAcercaDe
            //
            this.tsmAcercaDe.Name = "tsmAcercaDe";
            this.tsmAcercaDe.Size = new System.Drawing.Size(180, 22);
            this.tsmAcercaDe.Text = "&Acerca de...";
            this.tsmAcercaDe.Click += new System.EventHandler(this.tsmAcercaDe_Click);
            //
            // tsAccesos
            //
            this.tsAccesos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tsAccesos.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsAccesos.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbClientes,
            this.tsbProductos,
            this.tssAccesos1,
            this.tsbNuevaVenta,
            this.tsbConsultarVentas,
            this.tssAccesos2,
            this.tsbListaPrecios,
            this.tsbSalir});
            this.tsAccesos.Location = new System.Drawing.Point(0, 24);
            this.tsAccesos.Name = "tsAccesos";
            this.tsAccesos.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.tsAccesos.Size = new System.Drawing.Size(1024, 33);
            this.tsAccesos.TabIndex = 1;
            //
            // tsbClientes
            //
            this.tsbClientes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClientes.Name = "tsbClientes";
            this.tsbClientes.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.tsbClientes.Size = new System.Drawing.Size(76, 26);
            this.tsbClientes.Text = "Clientes";
            this.tsbClientes.Click += new System.EventHandler(this.tsmClientes_Click);
            //
            // tsbProductos
            //
            this.tsbProductos.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbProductos.Name = "tsbProductos";
            this.tsbProductos.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.tsbProductos.Size = new System.Drawing.Size(88, 26);
            this.tsbProductos.Text = "Productos";
            this.tsbProductos.Click += new System.EventHandler(this.tsmProductos_Click);
            //
            // tssAccesos1
            //
            this.tssAccesos1.Name = "tssAccesos1";
            this.tssAccesos1.Size = new System.Drawing.Size(6, 29);
            //
            // tsbNuevaVenta
            //
            this.tsbNuevaVenta.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNuevaVenta.Name = "tsbNuevaVenta";
            this.tsbNuevaVenta.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.tsbNuevaVenta.Size = new System.Drawing.Size(98, 26);
            this.tsbNuevaVenta.Text = "Nueva venta";
            this.tsbNuevaVenta.ToolTipText = "Nueva venta (F9)";
            this.tsbNuevaVenta.Click += new System.EventHandler(this.tsmNuevaVenta_Click);
            //
            // tsbConsultarVentas
            //
            this.tsbConsultarVentas.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbConsultarVentas.Name = "tsbConsultarVentas";
            this.tsbConsultarVentas.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.tsbConsultarVentas.Size = new System.Drawing.Size(127, 26);
            this.tsbConsultarVentas.Text = "Consultar ventas";
            this.tsbConsultarVentas.Click += new System.EventHandler(this.tsmConsultarVentas_Click);
            //
            // tssAccesos2
            //
            this.tssAccesos2.Name = "tssAccesos2";
            this.tssAccesos2.Size = new System.Drawing.Size(6, 29);
            //
            // tsbListaPrecios
            //
            this.tsbListaPrecios.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbListaPrecios.Name = "tsbListaPrecios";
            this.tsbListaPrecios.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.tsbListaPrecios.Size = new System.Drawing.Size(115, 26);
            this.tsbListaPrecios.Text = "Lista de precios";
            this.tsbListaPrecios.Click += new System.EventHandler(this.tsmListaPrecios_Click);
            //
            // tsbSalir
            //
            this.tsbSalir.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbSalir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSalir.Name = "tsbSalir";
            this.tsbSalir.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.tsbSalir.Size = new System.Drawing.Size(51, 26);
            this.tsbSalir.Text = "Salir";
            this.tsbSalir.Click += new System.EventHandler(this.tsmSalir_Click);
            //
            // ssEstado
            //
            this.ssEstado.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslUsuario,
            this.tslBaseDatos,
            this.tslFechaHora});
            this.ssEstado.Location = new System.Drawing.Point(0, 618);
            this.ssEstado.Name = "ssEstado";
            this.ssEstado.Size = new System.Drawing.Size(1024, 22);
            this.ssEstado.TabIndex = 3;
            //
            // tslUsuario
            //
            this.tslUsuario.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.tslUsuario.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.tslUsuario.Name = "tslUsuario";
            this.tslUsuario.Size = new System.Drawing.Size(54, 17);
            this.tslUsuario.Text = "Usuario:";
            //
            // tslBaseDatos
            //
            this.tslBaseDatos.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.tslBaseDatos.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.tslBaseDatos.Name = "tslBaseDatos";
            this.tslBaseDatos.Size = new System.Drawing.Size(26, 17);
            this.tslBaseDatos.Text = "BD:";
            //
            // tslFechaHora
            //
            this.tslFechaHora.Name = "tslFechaHora";
            this.tslFechaHora.Size = new System.Drawing.Size(929, 17);
            this.tslFechaHora.Spring = true;
            this.tslFechaHora.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlResumen
            //
            this.pnlResumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlResumen.Controls.Add(this.pnlTarjetaStock);
            this.pnlResumen.Controls.Add(this.pnlTarjetaTotal);
            this.pnlResumen.Controls.Add(this.pnlTarjetaVentas);
            this.pnlResumen.Controls.Add(this.lblResumen);
            this.pnlResumen.Controls.Add(this.lblBienvenida);
            this.pnlResumen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlResumen.Location = new System.Drawing.Point(0, 57);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(1024, 561);
            this.pnlResumen.TabIndex = 2;
            //
            // lblBienvenida
            //
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 15.75F);
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblBienvenida.Location = new System.Drawing.Point(26, 22);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(70, 30);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "Hola, ";
            //
            // lblResumen
            //
            this.lblResumen.AutoSize = true;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResumen.ForeColor = System.Drawing.Color.DimGray;
            this.lblResumen.Location = new System.Drawing.Point(29, 68);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(114, 19);
            this.lblResumen.TabIndex = 1;
            this.lblResumen.Text = "Resumen del día";
            //
            // pnlTarjetaVentas
            //
            this.pnlTarjetaVentas.BackColor = System.Drawing.Color.White;
            this.pnlTarjetaVentas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTarjetaVentas.Controls.Add(this.lblVentasHoy);
            this.pnlTarjetaVentas.Controls.Add(this.lblVentasHoyTitulo);
            this.pnlTarjetaVentas.Location = new System.Drawing.Point(30, 95);
            this.pnlTarjetaVentas.Name = "pnlTarjetaVentas";
            this.pnlTarjetaVentas.Size = new System.Drawing.Size(260, 110);
            this.pnlTarjetaVentas.TabIndex = 2;
            //
            // lblVentasHoyTitulo
            //
            this.lblVentasHoyTitulo.AutoSize = true;
            this.lblVentasHoyTitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVentasHoyTitulo.ForeColor = System.Drawing.Color.DimGray;
            this.lblVentasHoyTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblVentasHoyTitulo.Name = "lblVentasHoyTitulo";
            this.lblVentasHoyTitulo.Size = new System.Drawing.Size(92, 19);
            this.lblVentasHoyTitulo.TabIndex = 0;
            this.lblVentasHoyTitulo.Text = "Ventas de hoy";
            //
            // lblVentasHoy
            //
            this.lblVentasHoy.AutoSize = true;
            this.lblVentasHoy.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblVentasHoy.Location = new System.Drawing.Point(10, 42);
            this.lblVentasHoy.Name = "lblVentasHoy";
            this.lblVentasHoy.Size = new System.Drawing.Size(36, 45);
            this.lblVentasHoy.TabIndex = 1;
            this.lblVentasHoy.Text = "0";
            //
            // pnlTarjetaTotal
            //
            this.pnlTarjetaTotal.BackColor = System.Drawing.Color.White;
            this.pnlTarjetaTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTarjetaTotal.Controls.Add(this.lblTotalHoy);
            this.pnlTarjetaTotal.Controls.Add(this.lblTotalHoyTitulo);
            this.pnlTarjetaTotal.Location = new System.Drawing.Point(305, 95);
            this.pnlTarjetaTotal.Name = "pnlTarjetaTotal";
            this.pnlTarjetaTotal.Size = new System.Drawing.Size(260, 110);
            this.pnlTarjetaTotal.TabIndex = 3;
            //
            // lblTotalHoyTitulo
            //
            this.lblTotalHoyTitulo.AutoSize = true;
            this.lblTotalHoyTitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalHoyTitulo.ForeColor = System.Drawing.Color.DimGray;
            this.lblTotalHoyTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblTotalHoyTitulo.Name = "lblTotalHoyTitulo";
            this.lblTotalHoyTitulo.Size = new System.Drawing.Size(92, 19);
            this.lblTotalHoyTitulo.TabIndex = 0;
            this.lblTotalHoyTitulo.Text = "Facturado hoy";
            //
            // lblTotalHoy
            //
            this.lblTotalHoy.AutoSize = true;
            this.lblTotalHoy.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalHoy.Location = new System.Drawing.Point(10, 42);
            this.lblTotalHoy.Name = "lblTotalHoy";
            this.lblTotalHoy.Size = new System.Drawing.Size(97, 45);
            this.lblTotalHoy.TabIndex = 1;
            this.lblTotalHoy.Text = "$ 0,00";
            //
            // pnlTarjetaStock
            //
            this.pnlTarjetaStock.BackColor = System.Drawing.Color.White;
            this.pnlTarjetaStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTarjetaStock.Controls.Add(this.lnkStockBajo);
            this.pnlTarjetaStock.Controls.Add(this.lblStockBajoTitulo);
            this.pnlTarjetaStock.Location = new System.Drawing.Point(580, 95);
            this.pnlTarjetaStock.Name = "pnlTarjetaStock";
            this.pnlTarjetaStock.Size = new System.Drawing.Size(260, 110);
            this.pnlTarjetaStock.TabIndex = 4;
            //
            // lblStockBajoTitulo
            //
            this.lblStockBajoTitulo.AutoSize = true;
            this.lblStockBajoTitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStockBajoTitulo.ForeColor = System.Drawing.Color.DimGray;
            this.lblStockBajoTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblStockBajoTitulo.Name = "lblStockBajoTitulo";
            this.lblStockBajoTitulo.Size = new System.Drawing.Size(155, 19);
            this.lblStockBajoTitulo.TabIndex = 0;
            this.lblStockBajoTitulo.Text = "Stock bajo (clic para ver)";
            //
            // lnkStockBajo
            //
            this.lnkStockBajo.AutoSize = true;
            this.lnkStockBajo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lnkStockBajo.Location = new System.Drawing.Point(11, 48);
            this.lnkStockBajo.Name = "lnkStockBajo";
            this.lnkStockBajo.Size = new System.Drawing.Size(140, 32);
            this.lnkStockBajo.TabIndex = 1;
            this.lnkStockBajo.TabStop = true;
            this.lnkStockBajo.Text = "0 productos";
            this.lnkStockBajo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkStockBajo_LinkClicked);
            //
            // tmrReloj
            //
            this.tmrReloj.Interval = 1000;
            this.tmrReloj.Tick += new System.EventHandler(this.tmrReloj_Tick);
            //
            // frmMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 640);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.ssEstado);
            this.Controls.Add(this.tsAccesos);
            this.Controls.Add(this.mnuPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.mnuPrincipal;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Comercio - Tienda de ropa";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Activated += new System.EventHandler(this.frmMain_Activated);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.mnuPrincipal.ResumeLayout(false);
            this.mnuPrincipal.PerformLayout();
            this.tsAccesos.ResumeLayout(false);
            this.tsAccesos.PerformLayout();
            this.ssEstado.ResumeLayout(false);
            this.ssEstado.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.pnlTarjetaVentas.ResumeLayout(false);
            this.pnlTarjetaVentas.PerformLayout();
            this.pnlTarjetaTotal.ResumeLayout(false);
            this.pnlTarjetaTotal.PerformLayout();
            this.pnlTarjetaStock.ResumeLayout(false);
            this.pnlTarjetaStock.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem tsmArchivo;
        private System.Windows.Forms.ToolStripMenuItem tsmCambiarUsuario;
        private System.Windows.Forms.ToolStripMenuItem tsmBackup;
        private System.Windows.Forms.ToolStripSeparator tssArchivo;
        private System.Windows.Forms.ToolStripMenuItem tsmSalir;
        private System.Windows.Forms.ToolStripMenuItem tsmMaestros;
        private System.Windows.Forms.ToolStripMenuItem tsmClientes;
        private System.Windows.Forms.ToolStripMenuItem tsmProductos;
        private System.Windows.Forms.ToolStripSeparator tssMaestros;
        private System.Windows.Forms.ToolStripMenuItem tsmCategorias;
        private System.Windows.Forms.ToolStripMenuItem tsmTalles;
        private System.Windows.Forms.ToolStripMenuItem tsmColores;
        private System.Windows.Forms.ToolStripMenuItem tsmMetodosPago;
        private System.Windows.Forms.ToolStripMenuItem tsmVentas;
        private System.Windows.Forms.ToolStripMenuItem tsmNuevaVenta;
        private System.Windows.Forms.ToolStripMenuItem tsmConsultarVentas;
        private System.Windows.Forms.ToolStripMenuItem tsmReportes;
        private System.Windows.Forms.ToolStripMenuItem tsmCentroReportes;
        private System.Windows.Forms.ToolStripSeparator tssReportes;
        private System.Windows.Forms.ToolStripMenuItem tsmListadoClientes;
        private System.Windows.Forms.ToolStripMenuItem tsmListaPrecios;
        private System.Windows.Forms.ToolStripMenuItem tsmStockBajo;
        private System.Windows.Forms.ToolStripMenuItem tsmAdministracion;
        private System.Windows.Forms.ToolStripMenuItem tsmUsuarios;
        private System.Windows.Forms.ToolStripMenuItem tsmCambiarClave;
        private System.Windows.Forms.ToolStripMenuItem tsmAyuda;
        private System.Windows.Forms.ToolStripMenuItem tsmAcercaDe;
        private System.Windows.Forms.ToolStrip tsAccesos;
        private System.Windows.Forms.ToolStripButton tsbClientes;
        private System.Windows.Forms.ToolStripButton tsbProductos;
        private System.Windows.Forms.ToolStripSeparator tssAccesos1;
        private System.Windows.Forms.ToolStripButton tsbNuevaVenta;
        private System.Windows.Forms.ToolStripButton tsbConsultarVentas;
        private System.Windows.Forms.ToolStripSeparator tssAccesos2;
        private System.Windows.Forms.ToolStripButton tsbListaPrecios;
        private System.Windows.Forms.ToolStripButton tsbSalir;
        private System.Windows.Forms.StatusStrip ssEstado;
        private System.Windows.Forms.ToolStripStatusLabel tslUsuario;
        private System.Windows.Forms.ToolStripStatusLabel tslBaseDatos;
        private System.Windows.Forms.ToolStripStatusLabel tslFechaHora;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Panel pnlTarjetaVentas;
        private System.Windows.Forms.Label lblVentasHoyTitulo;
        private System.Windows.Forms.Label lblVentasHoy;
        private System.Windows.Forms.Panel pnlTarjetaTotal;
        private System.Windows.Forms.Label lblTotalHoyTitulo;
        private System.Windows.Forms.Label lblTotalHoy;
        private System.Windows.Forms.Panel pnlTarjetaStock;
        private System.Windows.Forms.Label lblStockBajoTitulo;
        private System.Windows.Forms.LinkLabel lnkStockBajo;
        private System.Windows.Forms.Timer tmrReloj;
    }
}
