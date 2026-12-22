namespace ComercioRopa.Formularios
{
    partial class frmProductos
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
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblFiltroCategoria = new System.Windows.Forms.Label();
            this.cboFiltroCategoria = new System.Windows.Forms.ComboBox();
            this.chkSoloStockBajo = new System.Windows.Forms.CheckBox();
            this.chkVerInactivos = new System.Windows.Forms.CheckBox();
            this.lblSinStock = new System.Windows.Forms.Label();
            this.lblStockBajo = new System.Windows.Forms.Label();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.lblIdProducto = new System.Windows.Forms.Label();
            this.txtIdProducto = new System.Windows.Forms.TextBox();
            this.lblCodigoBarra = new System.Windows.Forms.Label();
            this.txtCodigoBarra = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cboCategoria = new System.Windows.Forms.ComboBox();
            this.lblTalle = new System.Windows.Forms.Label();
            this.cboTalle = new System.Windows.Forms.ComboBox();
            this.lblColor = new System.Windows.Forms.Label();
            this.cboColor = new System.Windows.Forms.ComboBox();
            this.lblPrecioCosto = new System.Windows.Forms.Label();
            this.nudPrecioCosto = new System.Windows.Forms.NumericUpDown();
            this.lblPrecioVenta = new System.Windows.Forms.Label();
            this.nudPrecioVenta = new System.Windows.Forms.NumericUpDown();
            this.lblMargen = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.nudStock = new System.Windows.Forms.NumericUpDown();
            this.lblStockMinimo = new System.Windows.Forms.Label();
            this.nudStockMinimo = new System.Windows.Forms.NumericUpDown();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnNuevaVariante = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnListaPrecios = new System.Windows.Forms.Button();
            this.btnStockBajo = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.epValidacion = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecioCosto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecioVenta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStockMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epValidacion)).BeginInit();
            this.SuspendLayout();
            //
            // lblBuscar
            //
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(12, 15);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(45, 15);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "&Buscar:";
            //
            // txtBuscar
            //
            this.txtBuscar.Location = new System.Drawing.Point(65, 12);
            this.txtBuscar.MaxLength = 100;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(230, 23);
            this.txtBuscar.TabIndex = 1;
            this.txtBuscar.TextChanged += new System.EventHandler(this.Filtros_Changed);
            //
            // lblFiltroCategoria
            //
            this.lblFiltroCategoria.AutoSize = true;
            this.lblFiltroCategoria.Location = new System.Drawing.Point(310, 15);
            this.lblFiltroCategoria.Name = "lblFiltroCategoria";
            this.lblFiltroCategoria.Size = new System.Drawing.Size(61, 15);
            this.lblFiltroCategoria.TabIndex = 2;
            this.lblFiltroCategoria.Text = "Categoría:";
            //
            // cboFiltroCategoria
            //
            this.cboFiltroCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFiltroCategoria.FormattingEnabled = true;
            this.cboFiltroCategoria.Location = new System.Drawing.Point(378, 12);
            this.cboFiltroCategoria.Name = "cboFiltroCategoria";
            this.cboFiltroCategoria.Size = new System.Drawing.Size(170, 23);
            this.cboFiltroCategoria.TabIndex = 3;
            this.cboFiltroCategoria.SelectedIndexChanged += new System.EventHandler(this.Filtros_Changed);
            //
            // chkSoloStockBajo
            //
            this.chkSoloStockBajo.AutoSize = true;
            this.chkSoloStockBajo.Location = new System.Drawing.Point(565, 14);
            this.chkSoloStockBajo.Name = "chkSoloStockBajo";
            this.chkSoloStockBajo.Size = new System.Drawing.Size(108, 19);
            this.chkSoloStockBajo.TabIndex = 4;
            this.chkSoloStockBajo.Text = "Solo stock bajo";
            this.chkSoloStockBajo.UseVisualStyleBackColor = true;
            this.chkSoloStockBajo.CheckedChanged += new System.EventHandler(this.Filtros_Changed);
            //
            // chkVerInactivos
            //
            this.chkVerInactivos.AutoSize = true;
            this.chkVerInactivos.Location = new System.Drawing.Point(685, 14);
            this.chkVerInactivos.Name = "chkVerInactivos";
            this.chkVerInactivos.Size = new System.Drawing.Size(93, 19);
            this.chkVerInactivos.TabIndex = 5;
            this.chkVerInactivos.Text = "Ver inactivos";
            this.chkVerInactivos.UseVisualStyleBackColor = true;
            this.chkVerInactivos.CheckedChanged += new System.EventHandler(this.Filtros_Changed);
            //
            // lblSinStock
            //
            this.lblSinStock.BackColor = System.Drawing.Color.Salmon;
            this.lblSinStock.Location = new System.Drawing.Point(800, 14);
            this.lblSinStock.Name = "lblSinStock";
            this.lblSinStock.Size = new System.Drawing.Size(75, 19);
            this.lblSinStock.TabIndex = 6;
            this.lblSinStock.Text = "Sin stock";
            this.lblSinStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblStockBajo
            //
            this.lblStockBajo.BackColor = System.Drawing.Color.Khaki;
            this.lblStockBajo.Location = new System.Drawing.Point(880, 14);
            this.lblStockBajo.Name = "lblStockBajo";
            this.lblStockBajo.Size = new System.Drawing.Size(88, 19);
            this.lblStockBajo.TabIndex = 7;
            this.lblStockBajo.Text = "Stock bajo";
            this.lblStockBajo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // dgvProductos
            //
            this.dgvProductos.AllowUserToAddRows = false;
            this.dgvProductos.AllowUserToDeleteRows = false;
            this.dgvProductos.AllowUserToResizeRows = false;
            this.dgvProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductos.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.Location = new System.Drawing.Point(12, 45);
            this.dgvProductos.MultiSelect = false;
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.ReadOnly = true;
            this.dgvProductos.RowHeadersVisible = false;
            this.dgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.Size = new System.Drawing.Size(956, 280);
            this.dgvProductos.TabIndex = 8;
            this.dgvProductos.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvProductos_CellFormatting);
            this.dgvProductos.CurrentCellChanged += new System.EventHandler(this.dgvProductos_CurrentCellChanged);
            //
            // grpDatos
            //
            this.grpDatos.Controls.Add(this.chkActivo);
            this.grpDatos.Controls.Add(this.nudStockMinimo);
            this.grpDatos.Controls.Add(this.lblStockMinimo);
            this.grpDatos.Controls.Add(this.nudStock);
            this.grpDatos.Controls.Add(this.lblStock);
            this.grpDatos.Controls.Add(this.lblMargen);
            this.grpDatos.Controls.Add(this.nudPrecioVenta);
            this.grpDatos.Controls.Add(this.lblPrecioVenta);
            this.grpDatos.Controls.Add(this.nudPrecioCosto);
            this.grpDatos.Controls.Add(this.lblPrecioCosto);
            this.grpDatos.Controls.Add(this.cboColor);
            this.grpDatos.Controls.Add(this.lblColor);
            this.grpDatos.Controls.Add(this.cboTalle);
            this.grpDatos.Controls.Add(this.lblTalle);
            this.grpDatos.Controls.Add(this.cboCategoria);
            this.grpDatos.Controls.Add(this.lblCategoria);
            this.grpDatos.Controls.Add(this.txtDescripcion);
            this.grpDatos.Controls.Add(this.lblDescripcion);
            this.grpDatos.Controls.Add(this.txtCodigoBarra);
            this.grpDatos.Controls.Add(this.lblCodigoBarra);
            this.grpDatos.Controls.Add(this.txtIdProducto);
            this.grpDatos.Controls.Add(this.lblIdProducto);
            this.grpDatos.Location = new System.Drawing.Point(12, 335);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(956, 162);
            this.grpDatos.TabIndex = 9;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos del producto";
            //
            // lblIdProducto
            //
            this.lblIdProducto.AutoSize = true;
            this.lblIdProducto.Location = new System.Drawing.Point(15, 28);
            this.lblIdProducto.Name = "lblIdProducto";
            this.lblIdProducto.Size = new System.Drawing.Size(24, 15);
            this.lblIdProducto.TabIndex = 0;
            this.lblIdProducto.Text = "Nº:";
            //
            // txtIdProducto
            //
            this.txtIdProducto.Location = new System.Drawing.Point(110, 25);
            this.txtIdProducto.Name = "txtIdProducto";
            this.txtIdProducto.ReadOnly = true;
            this.txtIdProducto.Size = new System.Drawing.Size(70, 23);
            this.txtIdProducto.TabIndex = 1;
            this.txtIdProducto.TabStop = false;
            //
            // lblCodigoBarra
            //
            this.lblCodigoBarra.AutoSize = true;
            this.lblCodigoBarra.Location = new System.Drawing.Point(200, 28);
            this.lblCodigoBarra.Name = "lblCodigoBarra";
            this.lblCodigoBarra.Size = new System.Drawing.Size(68, 15);
            this.lblCodigoBarra.TabIndex = 2;
            this.lblCodigoBarra.Text = "Cód. barra:";
            //
            // txtCodigoBarra
            //
            this.txtCodigoBarra.Location = new System.Drawing.Point(280, 25);
            this.txtCodigoBarra.MaxLength = 30;
            this.txtCodigoBarra.Name = "txtCodigoBarra";
            this.txtCodigoBarra.Size = new System.Drawing.Size(160, 23);
            this.txtCodigoBarra.TabIndex = 3;
            //
            // lblDescripcion
            //
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(460, 28);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(72, 15);
            this.lblDescripcion.TabIndex = 4;
            this.lblDescripcion.Text = "Descripción:";
            //
            // txtDescripcion
            //
            this.txtDescripcion.Location = new System.Drawing.Point(545, 25);
            this.txtDescripcion.MaxLength = 100;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(270, 23);
            this.txtDescripcion.TabIndex = 5;
            //
            // lblCategoria
            //
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(15, 61);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(61, 15);
            this.lblCategoria.TabIndex = 6;
            this.lblCategoria.Text = "Categoría:";
            //
            // cboCategoria
            //
            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoria.FormattingEnabled = true;
            this.cboCategoria.Location = new System.Drawing.Point(110, 58);
            this.cboCategoria.Name = "cboCategoria";
            this.cboCategoria.Size = new System.Drawing.Size(190, 23);
            this.cboCategoria.TabIndex = 7;
            //
            // lblTalle
            //
            this.lblTalle.AutoSize = true;
            this.lblTalle.Location = new System.Drawing.Point(320, 61);
            this.lblTalle.Name = "lblTalle";
            this.lblTalle.Size = new System.Drawing.Size(34, 15);
            this.lblTalle.TabIndex = 8;
            this.lblTalle.Text = "Talle:";
            //
            // cboTalle
            //
            this.cboTalle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTalle.FormattingEnabled = true;
            this.cboTalle.Location = new System.Drawing.Point(365, 58);
            this.cboTalle.Name = "cboTalle";
            this.cboTalle.Size = new System.Drawing.Size(90, 23);
            this.cboTalle.TabIndex = 9;
            //
            // lblColor
            //
            this.lblColor.AutoSize = true;
            this.lblColor.Location = new System.Drawing.Point(475, 61);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(39, 15);
            this.lblColor.TabIndex = 10;
            this.lblColor.Text = "Color:";
            //
            // cboColor
            //
            this.cboColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboColor.FormattingEnabled = true;
            this.cboColor.Location = new System.Drawing.Point(520, 58);
            this.cboColor.Name = "cboColor";
            this.cboColor.Size = new System.Drawing.Size(150, 23);
            this.cboColor.TabIndex = 11;
            //
            // lblPrecioCosto
            //
            this.lblPrecioCosto.AutoSize = true;
            this.lblPrecioCosto.Location = new System.Drawing.Point(15, 94);
            this.lblPrecioCosto.Name = "lblPrecioCosto";
            this.lblPrecioCosto.Size = new System.Drawing.Size(52, 15);
            this.lblPrecioCosto.TabIndex = 12;
            this.lblPrecioCosto.Text = "P. costo:";
            //
            // nudPrecioCosto
            //
            this.nudPrecioCosto.DecimalPlaces = 2;
            this.nudPrecioCosto.Location = new System.Drawing.Point(110, 91);
            this.nudPrecioCosto.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.nudPrecioCosto.Name = "nudPrecioCosto";
            this.nudPrecioCosto.Size = new System.Drawing.Size(120, 23);
            this.nudPrecioCosto.TabIndex = 13;
            this.nudPrecioCosto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudPrecioCosto.ThousandsSeparator = true;
            this.nudPrecioCosto.ValueChanged += new System.EventHandler(this.Precios_ValueChanged);
            //
            // lblPrecioVenta
            //
            this.lblPrecioVenta.AutoSize = true;
            this.lblPrecioVenta.Location = new System.Drawing.Point(250, 94);
            this.lblPrecioVenta.Name = "lblPrecioVenta";
            this.lblPrecioVenta.Size = new System.Drawing.Size(53, 15);
            this.lblPrecioVenta.TabIndex = 14;
            this.lblPrecioVenta.Text = "P. venta:";
            //
            // nudPrecioVenta
            //
            this.nudPrecioVenta.DecimalPlaces = 2;
            this.nudPrecioVenta.Location = new System.Drawing.Point(315, 91);
            this.nudPrecioVenta.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.nudPrecioVenta.Name = "nudPrecioVenta";
            this.nudPrecioVenta.Size = new System.Drawing.Size(120, 23);
            this.nudPrecioVenta.TabIndex = 15;
            this.nudPrecioVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudPrecioVenta.ThousandsSeparator = true;
            this.nudPrecioVenta.ValueChanged += new System.EventHandler(this.Precios_ValueChanged);
            //
            // lblMargen
            //
            this.lblMargen.AutoSize = true;
            this.lblMargen.Location = new System.Drawing.Point(455, 94);
            this.lblMargen.Name = "lblMargen";
            this.lblMargen.Size = new System.Drawing.Size(66, 15);
            this.lblMargen.TabIndex = 16;
            this.lblMargen.Text = "Margen: —";
            //
            // lblStock
            //
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(15, 127);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(39, 15);
            this.lblStock.TabIndex = 17;
            this.lblStock.Text = "Stock:";
            //
            // nudStock
            //
            this.nudStock.Location = new System.Drawing.Point(110, 124);
            this.nudStock.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudStock.Name = "nudStock";
            this.nudStock.Size = new System.Drawing.Size(90, 23);
            this.nudStock.TabIndex = 18;
            this.nudStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudStock.ThousandsSeparator = true;
            //
            // lblStockMinimo
            //
            this.lblStockMinimo.AutoSize = true;
            this.lblStockMinimo.Location = new System.Drawing.Point(220, 127);
            this.lblStockMinimo.Name = "lblStockMinimo";
            this.lblStockMinimo.Size = new System.Drawing.Size(83, 15);
            this.lblStockMinimo.TabIndex = 19;
            this.lblStockMinimo.Text = "Stock mínimo:";
            //
            // nudStockMinimo
            //
            this.nudStockMinimo.Location = new System.Drawing.Point(315, 124);
            this.nudStockMinimo.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudStockMinimo.Name = "nudStockMinimo";
            this.nudStockMinimo.Size = new System.Drawing.Size(90, 23);
            this.nudStockMinimo.TabIndex = 20;
            this.nudStockMinimo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudStockMinimo.ThousandsSeparator = true;
            //
            // chkActivo
            //
            this.chkActivo.AutoSize = true;
            this.chkActivo.Location = new System.Drawing.Point(840, 27);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(60, 19);
            this.chkActivo.TabIndex = 21;
            this.chkActivo.Text = "Activo";
            this.chkActivo.UseVisualStyleBackColor = true;
            //
            // btnNuevo
            //
            this.btnNuevo.Location = new System.Drawing.Point(12, 507);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(90, 30);
            this.btnNuevo.TabIndex = 10;
            this.btnNuevo.Text = "&Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            //
            // btnNuevaVariante
            //
            this.btnNuevaVariante.Location = new System.Drawing.Point(108, 507);
            this.btnNuevaVariante.Name = "btnNuevaVariante";
            this.btnNuevaVariante.Size = new System.Drawing.Size(120, 30);
            this.btnNuevaVariante.TabIndex = 11;
            this.btnNuevaVariante.Text = "Nueva &variante";
            this.btnNuevaVariante.UseVisualStyleBackColor = true;
            this.btnNuevaVariante.Click += new System.EventHandler(this.btnNuevaVariante_Click);
            //
            // btnModificar
            //
            this.btnModificar.Location = new System.Drawing.Point(234, 507);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(90, 30);
            this.btnModificar.TabIndex = 12;
            this.btnModificar.Text = "&Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            //
            // btnEliminar
            //
            this.btnEliminar.Location = new System.Drawing.Point(330, 507);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(90, 30);
            this.btnEliminar.TabIndex = 13;
            this.btnEliminar.Text = "&Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            //
            // btnGuardar
            //
            this.btnGuardar.Location = new System.Drawing.Point(426, 507);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(90, 30);
            this.btnGuardar.TabIndex = 14;
            this.btnGuardar.Text = "&Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            //
            // btnCancelar
            //
            this.btnCancelar.Location = new System.Drawing.Point(522, 507);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 30);
            this.btnCancelar.TabIndex = 15;
            this.btnCancelar.Text = "&Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            //
            // btnListaPrecios
            //
            this.btnListaPrecios.Location = new System.Drawing.Point(668, 507);
            this.btnListaPrecios.Name = "btnListaPrecios";
            this.btnListaPrecios.Size = new System.Drawing.Size(110, 30);
            this.btnListaPrecios.TabIndex = 16;
            this.btnListaPrecios.Text = "&Lista de precios";
            this.btnListaPrecios.UseVisualStyleBackColor = true;
            this.btnListaPrecios.Click += new System.EventHandler(this.btnListaPrecios_Click);
            //
            // btnStockBajo
            //
            this.btnStockBajo.Location = new System.Drawing.Point(782, 507);
            this.btnStockBajo.Name = "btnStockBajo";
            this.btnStockBajo.Size = new System.Drawing.Size(90, 30);
            this.btnStockBajo.TabIndex = 17;
            this.btnStockBajo.Text = "&Stock bajo";
            this.btnStockBajo.UseVisualStyleBackColor = true;
            this.btnStockBajo.Click += new System.EventHandler(this.btnStockBajo_Click);
            //
            // btnCerrar
            //
            this.btnCerrar.Location = new System.Drawing.Point(878, 507);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(90, 30);
            this.btnCerrar.TabIndex = 18;
            this.btnCerrar.Text = "Ce&rrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            //
            // epValidacion
            //
            this.epValidacion.ContainerControl = this;
            //
            // frmProductos
            //
            this.AcceptButton = this.btnGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 549);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnStockBajo);
            this.Controls.Add(this.btnListaPrecios);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnNuevaVariante);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.dgvProductos);
            this.Controls.Add(this.lblStockBajo);
            this.Controls.Add(this.lblSinStock);
            this.Controls.Add(this.chkVerInactivos);
            this.Controls.Add(this.chkSoloStockBajo);
            this.Controls.Add(this.cboFiltroCategoria);
            this.Controls.Add(this.lblFiltroCategoria);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.lblBuscar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmProductos";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Productos";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmProductos_FormClosing);
            this.Load += new System.EventHandler(this.frmProductos_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmProductos_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecioCosto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecioVenta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStockMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epValidacion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblFiltroCategoria;
        private System.Windows.Forms.ComboBox cboFiltroCategoria;
        private System.Windows.Forms.CheckBox chkSoloStockBajo;
        private System.Windows.Forms.CheckBox chkVerInactivos;
        private System.Windows.Forms.Label lblSinStock;
        private System.Windows.Forms.Label lblStockBajo;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblIdProducto;
        private System.Windows.Forms.TextBox txtIdProducto;
        private System.Windows.Forms.Label lblCodigoBarra;
        private System.Windows.Forms.TextBox txtCodigoBarra;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Label lblTalle;
        private System.Windows.Forms.ComboBox cboTalle;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.ComboBox cboColor;
        private System.Windows.Forms.Label lblPrecioCosto;
        private System.Windows.Forms.NumericUpDown nudPrecioCosto;
        private System.Windows.Forms.Label lblPrecioVenta;
        private System.Windows.Forms.NumericUpDown nudPrecioVenta;
        private System.Windows.Forms.Label lblMargen;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown nudStock;
        private System.Windows.Forms.Label lblStockMinimo;
        private System.Windows.Forms.NumericUpDown nudStockMinimo;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnNuevaVariante;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnListaPrecios;
        private System.Windows.Forms.Button btnStockBajo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.ErrorProvider epValidacion;
    }
}
