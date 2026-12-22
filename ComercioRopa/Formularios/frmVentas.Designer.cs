namespace ComercioRopa.Formularios
{
    partial class frmVentas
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
            System.Windows.Forms.DataGridViewCellStyle estiloPrecio = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloCantidad = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloSubtotal = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblNroVenta = new System.Windows.Forms.Label();
            this.lblVendedor = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.txtIdCliente = new System.Windows.Forms.TextBox();
            this.lblRazonSocial = new System.Windows.Forms.Label();
            this.btnBuscarCliente = new System.Windows.Forms.Button();
            this.lblCondicionIva = new System.Windows.Forms.Label();
            this.lblTipoComprobante = new System.Windows.Forms.Label();
            this.grpPago = new System.Windows.Forms.GroupBox();
            this.lblMetodoPago = new System.Windows.Forms.Label();
            this.cboMetodoPago = new System.Windows.Forms.ComboBox();
            this.grpProducto = new System.Windows.Forms.GroupBox();
            this.btnBuscarProducto = new System.Windows.Forms.Button();
            this.lblProductoInfo = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            this.colDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTalle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecioUnitario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bsDetalle = new System.Windows.Forms.BindingSource(this.components);
            this.lblCantArticulos = new System.Windows.Forms.Label();
            this.lblNetoTitulo = new System.Windows.Forms.Label();
            this.lblNeto = new System.Windows.Forms.Label();
            this.lblIvaTitulo = new System.Windows.Forms.Label();
            this.lblIva = new System.Windows.Forms.Label();
            this.lblTotalTitulo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnConsultarVentas = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnFinalizar = new System.Windows.Forms.Button();
            this.tmrReloj = new System.Windows.Forms.Timer(this.components);
            this.grpCliente.SuspendLayout();
            this.grpPago.SuspendLayout();
            this.grpProducto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsDetalle)).BeginInit();
            this.SuspendLayout();
            //
            // lblNroVenta
            //
            this.lblNroVenta.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNroVenta.Location = new System.Drawing.Point(12, 9);
            this.lblNroVenta.Name = "lblNroVenta";
            this.lblNroVenta.Size = new System.Drawing.Size(480, 25);
            this.lblNroVenta.TabIndex = 0;
            this.lblNroVenta.Text = "Venta nueva";
            this.lblNroVenta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblVendedor
            //
            this.lblVendedor.Location = new System.Drawing.Point(500, 9);
            this.lblVendedor.Name = "lblVendedor";
            this.lblVendedor.Size = new System.Drawing.Size(280, 25);
            this.lblVendedor.TabIndex = 1;
            this.lblVendedor.Text = "Vendedor:";
            this.lblVendedor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFecha
            //
            this.lblFecha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFecha.Location = new System.Drawing.Point(788, 9);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(200, 25);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "00/00/0000 00:00:00";
            this.lblFecha.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // grpCliente
            //
            this.grpCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCliente.Controls.Add(this.lblTipoComprobante);
            this.grpCliente.Controls.Add(this.lblCondicionIva);
            this.grpCliente.Controls.Add(this.btnBuscarCliente);
            this.grpCliente.Controls.Add(this.lblRazonSocial);
            this.grpCliente.Controls.Add(this.txtIdCliente);
            this.grpCliente.Controls.Add(this.lblCliente);
            this.grpCliente.Location = new System.Drawing.Point(12, 40);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(640, 100);
            this.grpCliente.TabIndex = 3;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Cliente";
            //
            // lblCliente
            //
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(15, 30);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(24, 15);
            this.lblCliente.TabIndex = 0;
            this.lblCliente.Text = "Nº:";
            //
            // txtIdCliente
            //
            this.txtIdCliente.Location = new System.Drawing.Point(45, 27);
            this.txtIdCliente.Name = "txtIdCliente";
            this.txtIdCliente.ReadOnly = true;
            this.txtIdCliente.Size = new System.Drawing.Size(55, 23);
            this.txtIdCliente.TabIndex = 1;
            this.txtIdCliente.TabStop = false;
            this.txtIdCliente.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblRazonSocial
            //
            this.lblRazonSocial.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRazonSocial.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRazonSocial.Location = new System.Drawing.Point(108, 25);
            this.lblRazonSocial.Name = "lblRazonSocial";
            this.lblRazonSocial.Size = new System.Drawing.Size(370, 27);
            this.lblRazonSocial.TabIndex = 2;
            this.lblRazonSocial.Text = "CONSUMIDOR FINAL";
            this.lblRazonSocial.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnBuscarCliente
            //
            this.btnBuscarCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscarCliente.Location = new System.Drawing.Point(488, 23);
            this.btnBuscarCliente.Name = "btnBuscarCliente";
            this.btnBuscarCliente.Size = new System.Drawing.Size(140, 30);
            this.btnBuscarCliente.TabIndex = 3;
            this.btnBuscarCliente.Text = "Buscar cliente (F2)";
            this.btnBuscarCliente.UseVisualStyleBackColor = true;
            this.btnBuscarCliente.Click += new System.EventHandler(this.btnBuscarCliente_Click);
            //
            // lblCondicionIva
            //
            this.lblCondicionIva.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCondicionIva.ForeColor = System.Drawing.Color.DimGray;
            this.lblCondicionIva.Location = new System.Drawing.Point(15, 64);
            this.lblCondicionIva.Name = "lblCondicionIva";
            this.lblCondicionIva.Size = new System.Drawing.Size(463, 20);
            this.lblCondicionIva.TabIndex = 4;
            this.lblCondicionIva.Text = "Condición IVA:";
            this.lblCondicionIva.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTipoComprobante
            //
            this.lblTipoComprobante.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTipoComprobante.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTipoComprobante.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTipoComprobante.Location = new System.Drawing.Point(488, 60);
            this.lblTipoComprobante.Name = "lblTipoComprobante";
            this.lblTipoComprobante.Size = new System.Drawing.Size(140, 28);
            this.lblTipoComprobante.TabIndex = 5;
            this.lblTipoComprobante.Text = "Comprobante B";
            this.lblTipoComprobante.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // grpPago
            //
            this.grpPago.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPago.Controls.Add(this.cboMetodoPago);
            this.grpPago.Controls.Add(this.lblMetodoPago);
            this.grpPago.Location = new System.Drawing.Point(664, 40);
            this.grpPago.Name = "grpPago";
            this.grpPago.Size = new System.Drawing.Size(324, 100);
            this.grpPago.TabIndex = 4;
            this.grpPago.TabStop = false;
            this.grpPago.Text = "Pago";
            //
            // lblMetodoPago
            //
            this.lblMetodoPago.AutoSize = true;
            this.lblMetodoPago.Location = new System.Drawing.Point(15, 30);
            this.lblMetodoPago.Name = "lblMetodoPago";
            this.lblMetodoPago.Size = new System.Drawing.Size(97, 15);
            this.lblMetodoPago.TabIndex = 0;
            this.lblMetodoPago.Text = "&Método de pago:";
            //
            // cboMetodoPago
            //
            this.cboMetodoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMetodoPago.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboMetodoPago.FormattingEnabled = true;
            this.cboMetodoPago.Location = new System.Drawing.Point(15, 54);
            this.cboMetodoPago.Name = "cboMetodoPago";
            this.cboMetodoPago.Size = new System.Drawing.Size(294, 25);
            this.cboMetodoPago.TabIndex = 1;
            //
            // grpProducto
            //
            this.grpProducto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpProducto.Controls.Add(this.btnAgregar);
            this.grpProducto.Controls.Add(this.nudCantidad);
            this.grpProducto.Controls.Add(this.lblCantidad);
            this.grpProducto.Controls.Add(this.lblProductoInfo);
            this.grpProducto.Controls.Add(this.btnBuscarProducto);
            this.grpProducto.Location = new System.Drawing.Point(12, 148);
            this.grpProducto.Name = "grpProducto";
            this.grpProducto.Size = new System.Drawing.Size(976, 70);
            this.grpProducto.TabIndex = 5;
            this.grpProducto.TabStop = false;
            this.grpProducto.Text = "Producto";
            //
            // btnBuscarProducto
            //
            this.btnBuscarProducto.Location = new System.Drawing.Point(15, 25);
            this.btnBuscarProducto.Name = "btnBuscarProducto";
            this.btnBuscarProducto.Size = new System.Drawing.Size(165, 30);
            this.btnBuscarProducto.TabIndex = 0;
            this.btnBuscarProducto.Text = "Buscar &producto (F4)";
            this.btnBuscarProducto.UseVisualStyleBackColor = true;
            this.btnBuscarProducto.Click += new System.EventHandler(this.btnBuscarProducto_Click);
            //
            // lblProductoInfo
            //
            this.lblProductoInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblProductoInfo.BackColor = System.Drawing.SystemColors.Window;
            this.lblProductoInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblProductoInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblProductoInfo.Location = new System.Drawing.Point(190, 25);
            this.lblProductoInfo.Name = "lblProductoInfo";
            this.lblProductoInfo.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblProductoInfo.Size = new System.Drawing.Size(530, 30);
            this.lblProductoInfo.TabIndex = 1;
            this.lblProductoInfo.Text = "Elegí un producto con \"Buscar producto (F4)\".";
            this.lblProductoInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCantidad
            //
            this.lblCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(732, 33);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(58, 15);
            this.lblCantidad.TabIndex = 2;
            this.lblCantidad.Text = "&Cantidad:";
            //
            // nudCantidad
            //
            this.nudCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nudCantidad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudCantidad.Location = new System.Drawing.Point(796, 28);
            this.nudCantidad.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.nudCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(70, 25);
            this.nudCantidad.TabIndex = 3;
            this.nudCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // btnAgregar
            //
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregar.Location = new System.Drawing.Point(876, 25);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(85, 30);
            this.btnAgregar.TabIndex = 4;
            this.btnAgregar.Text = "&Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            //
            // dgvDetalle
            //
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.AllowUserToDeleteRows = false;
            this.dgvDetalle.AllowUserToResizeRows = false;
            this.dgvDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalle.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalle.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDescripcion,
            this.colTalle,
            this.colColor,
            this.colPrecioUnitario,
            this.colCantidad,
            this.colSubtotal});
            this.dgvDetalle.DataSource = this.bsDetalle;
            this.dgvDetalle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvDetalle.Location = new System.Drawing.Point(12, 226);
            this.dgvDetalle.MultiSelect = false;
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.RowHeadersVisible = false;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(976, 292);
            this.dgvDetalle.TabIndex = 6;
            this.dgvDetalle.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvDetalle_KeyDown);
            //
            // colDescripcion
            //
            this.colDescripcion.DataPropertyName = "Descripcion";
            this.colDescripcion.FillWeight = 40F;
            this.colDescripcion.HeaderText = "Descripción";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.ReadOnly = true;
            //
            // colTalle
            //
            this.colTalle.DataPropertyName = "Talle";
            this.colTalle.FillWeight = 9F;
            this.colTalle.HeaderText = "Talle";
            this.colTalle.Name = "colTalle";
            this.colTalle.ReadOnly = true;
            //
            // colColor
            //
            this.colColor.DataPropertyName = "Color";
            this.colColor.FillWeight = 13F;
            this.colColor.HeaderText = "Color";
            this.colColor.Name = "colColor";
            this.colColor.ReadOnly = true;
            //
            // colPrecioUnitario
            //
            this.colPrecioUnitario.DataPropertyName = "PrecioUnitario";
            estiloPrecio.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloPrecio.Format = "N2";
            this.colPrecioUnitario.DefaultCellStyle = estiloPrecio;
            this.colPrecioUnitario.FillWeight = 14F;
            this.colPrecioUnitario.HeaderText = "P. unitario";
            this.colPrecioUnitario.Name = "colPrecioUnitario";
            this.colPrecioUnitario.ReadOnly = true;
            //
            // colCantidad
            //
            this.colCantidad.DataPropertyName = "Cantidad";
            estiloCantidad.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloCantidad.Format = "N0";
            this.colCantidad.DefaultCellStyle = estiloCantidad;
            this.colCantidad.FillWeight = 8F;
            this.colCantidad.HeaderText = "Cant.";
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.ReadOnly = true;
            //
            // colSubtotal
            //
            this.colSubtotal.DataPropertyName = "Subtotal";
            estiloSubtotal.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloSubtotal.Format = "N2";
            this.colSubtotal.DefaultCellStyle = estiloSubtotal;
            this.colSubtotal.FillWeight = 16F;
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            //
            // lblCantArticulos
            //
            this.lblCantArticulos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCantArticulos.ForeColor = System.Drawing.Color.DimGray;
            this.lblCantArticulos.Location = new System.Drawing.Point(12, 528);
            this.lblCantArticulos.Name = "lblCantArticulos";
            this.lblCantArticulos.Size = new System.Drawing.Size(400, 20);
            this.lblCantArticulos.TabIndex = 7;
            this.lblCantArticulos.Text = "Artículos: 0";
            //
            // lblNetoTitulo
            //
            this.lblNetoTitulo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNetoTitulo.Location = new System.Drawing.Point(628, 528);
            this.lblNetoTitulo.Name = "lblNetoTitulo";
            this.lblNetoTitulo.Size = new System.Drawing.Size(160, 20);
            this.lblNetoTitulo.TabIndex = 8;
            this.lblNetoTitulo.Text = "Neto gravado:";
            this.lblNetoTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblNeto
            //
            this.lblNeto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNeto.Location = new System.Drawing.Point(794, 528);
            this.lblNeto.Name = "lblNeto";
            this.lblNeto.Size = new System.Drawing.Size(194, 20);
            this.lblNeto.TabIndex = 9;
            this.lblNeto.Text = "$ 0,00";
            this.lblNeto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblIvaTitulo
            //
            this.lblIvaTitulo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIvaTitulo.Location = new System.Drawing.Point(628, 550);
            this.lblIvaTitulo.Name = "lblIvaTitulo";
            this.lblIvaTitulo.Size = new System.Drawing.Size(160, 20);
            this.lblIvaTitulo.TabIndex = 10;
            this.lblIvaTitulo.Text = "IVA 21 %:";
            this.lblIvaTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblIva
            //
            this.lblIva.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIva.Location = new System.Drawing.Point(794, 550);
            this.lblIva.Name = "lblIva";
            this.lblIva.Size = new System.Drawing.Size(194, 20);
            this.lblIva.TabIndex = 11;
            this.lblIva.Text = "$ 0,00";
            this.lblIva.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTotalTitulo
            //
            this.lblTotalTitulo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitulo.Location = new System.Drawing.Point(628, 574);
            this.lblTotalTitulo.Name = "lblTotalTitulo";
            this.lblTotalTitulo.Size = new System.Drawing.Size(160, 36);
            this.lblTotalTitulo.TabIndex = 12;
            this.lblTotalTitulo.Text = "TOTAL:";
            this.lblTotalTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTotal
            //
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(794, 572);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(194, 40);
            this.lblTotal.TabIndex = 13;
            this.lblTotal.Text = "$ 0,00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnQuitar
            //
            this.btnQuitar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQuitar.Location = new System.Drawing.Point(12, 620);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(120, 32);
            this.btnQuitar.TabIndex = 15;
            this.btnQuitar.Text = "&Quitar (F3)";
            this.btnQuitar.UseVisualStyleBackColor = true;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            //
            // btnCancelar
            //
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancelar.Location = new System.Drawing.Point(138, 620);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(150, 32);
            this.btnCancelar.TabIndex = 16;
            this.btnCancelar.Text = "Cancelar venta (Esc)";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            //
            // btnConsultarVentas
            //
            this.btnConsultarVentas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnConsultarVentas.Location = new System.Drawing.Point(294, 620);
            this.btnConsultarVentas.Name = "btnConsultarVentas";
            this.btnConsultarVentas.Size = new System.Drawing.Size(160, 32);
            this.btnConsultarVentas.TabIndex = 17;
            this.btnConsultarVentas.Text = "Consultar ventas (F5)";
            this.btnConsultarVentas.UseVisualStyleBackColor = true;
            this.btnConsultarVentas.Click += new System.EventHandler(this.btnConsultarVentas_Click);
            //
            // btnCerrar
            //
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCerrar.Location = new System.Drawing.Point(460, 620);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(90, 32);
            this.btnCerrar.TabIndex = 18;
            this.btnCerrar.Text = "Ce&rrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            //
            // btnFinalizar
            //
            this.btnFinalizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFinalizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnFinalizar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnFinalizar.ForeColor = System.Drawing.Color.White;
            this.btnFinalizar.Location = new System.Drawing.Point(798, 618);
            this.btnFinalizar.Name = "btnFinalizar";
            this.btnFinalizar.Size = new System.Drawing.Size(190, 36);
            this.btnFinalizar.TabIndex = 14;
            this.btnFinalizar.Text = "FINALIZAR (F12)";
            this.btnFinalizar.UseVisualStyleBackColor = false;
            this.btnFinalizar.Click += new System.EventHandler(this.btnFinalizar_Click);
            //
            // tmrReloj
            //
            this.tmrReloj.Interval = 1000;
            this.tmrReloj.Tick += new System.EventHandler(this.tmrReloj_Tick);
            //
            // frmVentas
            //
            this.AcceptButton = this.btnAgregar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 664);
            this.Controls.Add(this.btnFinalizar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnConsultarVentas);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblTotalTitulo);
            this.Controls.Add(this.lblIva);
            this.Controls.Add(this.lblIvaTitulo);
            this.Controls.Add(this.lblNeto);
            this.Controls.Add(this.lblNetoTitulo);
            this.Controls.Add(this.lblCantArticulos);
            this.Controls.Add(this.dgvDetalle);
            this.Controls.Add(this.grpProducto);
            this.Controls.Add(this.grpPago);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblVendedor);
            this.Controls.Add(this.lblNroVenta);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1016, 703);
            this.Name = "frmVentas";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ventas";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmVentas_FormClosing);
            this.Load += new System.EventHandler(this.frmVentas_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmVentas_KeyDown);
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            this.grpPago.ResumeLayout(false);
            this.grpPago.PerformLayout();
            this.grpProducto.ResumeLayout(false);
            this.grpProducto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsDetalle)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblNroVenta;
        private System.Windows.Forms.Label lblVendedor;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtIdCliente;
        private System.Windows.Forms.Label lblRazonSocial;
        private System.Windows.Forms.Button btnBuscarCliente;
        private System.Windows.Forms.Label lblCondicionIva;
        private System.Windows.Forms.Label lblTipoComprobante;
        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.Label lblMetodoPago;
        private System.Windows.Forms.ComboBox cboMetodoPago;
        private System.Windows.Forms.GroupBox grpProducto;
        private System.Windows.Forms.Button btnBuscarProducto;
        private System.Windows.Forms.Label lblProductoInfo;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dgvDetalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colColor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecioUnitario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.BindingSource bsDetalle;
        private System.Windows.Forms.Label lblCantArticulos;
        private System.Windows.Forms.Label lblNetoTitulo;
        private System.Windows.Forms.Label lblNeto;
        private System.Windows.Forms.Label lblIvaTitulo;
        private System.Windows.Forms.Label lblIva;
        private System.Windows.Forms.Label lblTotalTitulo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnConsultarVentas;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnFinalizar;
        private System.Windows.Forms.Timer tmrReloj;
    }
}
