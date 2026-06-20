namespace Proy1_Eq__Prob_02_05.Views
{
    partial class UcRestaurante
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelCliente;
        private System.Windows.Forms.TextBox txtRestaurante;
        private System.Windows.Forms.ComboBox cboDiaVenta;
        private System.Windows.Forms.TextBox txtNumeroFactura;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.ComboBox cboGenero;
        private System.Windows.Forms.NumericUpDown nudEdad;
        private System.Windows.Forms.ComboBox cboMetodoPago;
        private System.Windows.Forms.NumericUpDown nudPagoRecibido;
        private FontAwesome.Sharp.IconButton btnNuevoCliente;
        private FontAwesome.Sharp.IconButton btnVerResumen;
        private System.Windows.Forms.Panel panelCentro;
        private System.Windows.Forms.Label lblMenuTitulo;
        private System.Windows.Forms.DataGridView dgvMenu;
        private FontAwesome.Sharp.IconButton btnAgregarProducto;
        private System.Windows.Forms.Label lblPedidoTitulo;
        private System.Windows.Forms.DataGridView dgvPedido;
        private FontAwesome.Sharp.IconButton btnQuitarProducto;
        private System.Windows.Forms.Panel panelFactura;
        private System.Windows.Forms.Label lblFacturaTitulo;
        private System.Windows.Forms.Label badgePromo;
        private System.Windows.Forms.Label badgeJubilados;
        private System.Windows.Forms.Label badgeItbms;
        private System.Windows.Forms.Label lblSubtotalValor;
        private System.Windows.Forms.Label lblPromocionValor;
        private System.Windows.Forms.Label lblDescuentoValor;
        private System.Windows.Forms.Label lblItbmsValor;
        private System.Windows.Forms.Label lblTotalValor;
        private System.Windows.Forms.Label lblPagoValor;
        private System.Windows.Forms.Label lblCambioValor;
        private FontAwesome.Sharp.IconButton btnGenerarFactura;
        private FontAwesome.Sharp.IconButton btnRegistrarVenta;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelCliente = new System.Windows.Forms.Panel();
            this.txtRestaurante = new System.Windows.Forms.TextBox();
            this.cboDiaVenta = new System.Windows.Forms.ComboBox();
            this.txtNumeroFactura = new System.Windows.Forms.TextBox();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.cboGenero = new System.Windows.Forms.ComboBox();
            this.nudEdad = new System.Windows.Forms.NumericUpDown();
            this.cboMetodoPago = new System.Windows.Forms.ComboBox();
            this.nudPagoRecibido = new System.Windows.Forms.NumericUpDown();
            this.btnNuevoCliente = new FontAwesome.Sharp.IconButton();
            this.btnVerResumen = new FontAwesome.Sharp.IconButton();
            this.panelCentro = new System.Windows.Forms.Panel();
            this.lblMenuTitulo = new System.Windows.Forms.Label();
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            this.btnAgregarProducto = new FontAwesome.Sharp.IconButton();
            this.lblPedidoTitulo = new System.Windows.Forms.Label();
            this.dgvPedido = new System.Windows.Forms.DataGridView();
            this.btnQuitarProducto = new FontAwesome.Sharp.IconButton();
            this.panelFactura = new System.Windows.Forms.Panel();
            this.lblFacturaTitulo = new System.Windows.Forms.Label();
            this.badgePromo = new System.Windows.Forms.Label();
            this.badgeJubilados = new System.Windows.Forms.Label();
            this.badgeItbms = new System.Windows.Forms.Label();
            this.lblSubtotalValor = new System.Windows.Forms.Label();
            this.lblPromocionValor = new System.Windows.Forms.Label();
            this.lblDescuentoValor = new System.Windows.Forms.Label();
            this.lblItbmsValor = new System.Windows.Forms.Label();
            this.lblTotalValor = new System.Windows.Forms.Label();
            this.lblPagoValor = new System.Windows.Forms.Label();
            this.lblCambioValor = new System.Windows.Forms.Label();
            this.btnGenerarFactura = new FontAwesome.Sharp.IconButton();
            this.btnRegistrarVenta = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();

            this.panelCliente.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.panelCliente.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelCliente.Width = 300;
            CrearTitulo(this.panelCliente, "DATOS DE VENTA Y CLIENTE", 16);
            CrearCampo(this.panelCliente, "Nombre del restaurante", this.txtRestaurante, 44);
            this.txtRestaurante.Text = "Restaurante Académico";
            CrearCampo(this.panelCliente, "Día de venta", this.cboDiaVenta, 98);
            this.cboDiaVenta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiaVenta.Items.AddRange(new object[] { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" });
            CrearCampo(this.panelCliente, "Código de factura", this.txtNumeroFactura, 152);
            this.txtNumeroFactura.Text = "FAC-0001";
            CrearCampo(this.panelCliente, "Nombre del cliente", this.txtCliente, 206);
            CrearCampo(this.panelCliente, "Género", this.cboGenero, 260);
            this.cboGenero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGenero.Items.AddRange(new object[] { "Mujer", "Hombre", "Otro / No indica" });
            CrearCampo(this.panelCliente, "Edad", this.nudEdad, 314);
            this.nudEdad.Minimum = 0; this.nudEdad.Maximum = 120;
            CrearCampo(this.panelCliente, "Método de pago", this.cboMetodoPago, 368);
            this.cboMetodoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMetodoPago.Items.AddRange(new object[] { "Efectivo", "Tarjeta", "Transferencia" });
            CrearCampo(this.panelCliente, "Pago recibido", this.nudPagoRecibido, 422);
            this.nudPagoRecibido.DecimalPlaces = 2; this.nudPagoRecibido.Maximum = 100000; this.nudPagoRecibido.ThousandsSeparator = true;
            ConfigurarBoton(this.btnNuevoCliente, "Nuevo cliente", FontAwesome.Sharp.IconChar.UserPlus, System.Drawing.Color.FromArgb(37, 99, 235));
            this.btnNuevoCliente.Location = new System.Drawing.Point(20, 490); this.btnNuevoCliente.Size = new System.Drawing.Size(260, 42);
            ConfigurarBoton(this.btnVerResumen, "Ver resumen", FontAwesome.Sharp.IconChar.ChartLine, System.Drawing.Color.FromArgb(71, 85, 105));
            this.btnVerResumen.Location = new System.Drawing.Point(20, 540); this.btnVerResumen.Size = new System.Drawing.Size(260, 42);
            this.btnNuevoCliente.Click += new System.EventHandler(this.btnNuevoCliente_Click);
            this.btnVerResumen.Click += new System.EventHandler(this.btnVerResumen_Click);
            this.panelCliente.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnNuevoCliente, this.btnVerResumen });

            this.panelFactura.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelFactura.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelFactura.Width = 300;
            this.lblFacturaTitulo.Text = "Resumen de factura";
            this.lblFacturaTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblFacturaTitulo.ForeColor = System.Drawing.Color.White;
            this.lblFacturaTitulo.Location = new System.Drawing.Point(20, 18); this.lblFacturaTitulo.Size = new System.Drawing.Size(260, 38);
            ConfigurarBadge(this.badgePromo, "50% L–V", System.Drawing.Color.FromArgb(37, 99, 235), 20, 62, 76);
            ConfigurarBadge(this.badgeJubilados, "15% JUB.", System.Drawing.Color.FromArgb(6, 182, 212), 101, 62, 78);
            ConfigurarBadge(this.badgeItbms, "ITBMS ASUMIDO", System.Drawing.Color.FromArgb(34, 197, 94), 184, 62, 96);
            int y = 112;
            CrearLineaFactura(this.panelFactura, "Subtotal", this.lblSubtotalValor, "$0.00", y); y += 42;
            CrearLineaFactura(this.panelFactura, "Promoción aplicada", this.lblPromocionValor, "$0.00", y); y += 42;
            CrearLineaFactura(this.panelFactura, "Descuento jubilado", this.lblDescuentoValor, "$0.00", y); y += 42;
            CrearLineaFactura(this.panelFactura, "ITBMS asumido (7%)", this.lblItbmsValor, "$0.00", y); y += 56;
            CrearLineaFactura(this.panelFactura, "TOTAL A PAGAR", this.lblTotalValor, "$0.00", y);
            this.lblTotalValor.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalValor.ForeColor = System.Drawing.Color.FromArgb(34, 197, 94); y += 66;
            CrearLineaFactura(this.panelFactura, "Pago recibido", this.lblPagoValor, "$0.00", y); y += 42;
            CrearLineaFactura(this.panelFactura, "Cambio", this.lblCambioValor, "$0.00", y); y += 58;
            ConfigurarBoton(this.btnGenerarFactura, "Generar factura", FontAwesome.Sharp.IconChar.Receipt, System.Drawing.Color.FromArgb(6, 182, 212));
            this.btnGenerarFactura.Location = new System.Drawing.Point(20, y); this.btnGenerarFactura.Size = new System.Drawing.Size(260, 42);
            ConfigurarBoton(this.btnRegistrarVenta, "Registrar venta", FontAwesome.Sharp.IconChar.FileInvoiceDollar, System.Drawing.Color.FromArgb(34, 197, 94));
            this.btnRegistrarVenta.Location = new System.Drawing.Point(20, y + 50); this.btnRegistrarVenta.Size = new System.Drawing.Size(260, 42);
            this.btnGenerarFactura.Click += new System.EventHandler(this.btnGenerarFactura_Click);
            this.btnRegistrarVenta.Click += new System.EventHandler(this.btnRegistrarVenta_Click);
            this.panelFactura.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblFacturaTitulo, this.badgePromo, this.badgeJubilados, this.badgeItbms, this.btnGenerarFactura, this.btnRegistrarVenta });

            this.panelCentro.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.panelCentro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMenuTitulo.Text = "Menú disponible";
            this.lblMenuTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblMenuTitulo.ForeColor = System.Drawing.Color.White;
            this.lblMenuTitulo.Location = new System.Drawing.Point(18, 12); this.lblMenuTitulo.AutoSize = true;
            this.dgvMenu.Location = new System.Drawing.Point(18, 44); this.dgvMenu.Size = new System.Drawing.Size(510, 238);
            this.dgvMenu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dgvMenu.AllowUserToAddRows = false; this.dgvMenu.AllowUserToDeleteRows = false;
            this.dgvMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenu.MultiSelect = false; this.dgvMenu.RowTemplate.Height = 30;
            this.dgvMenu.Columns.Add("colCodigo", "Código"); this.dgvMenu.Columns.Add("colProducto", "Producto");
            this.dgvMenu.Columns.Add("colPrecio", "Precio"); this.dgvMenu.Columns.Add("colCantidad", "Cantidad");
            this.dgvMenu.Columns[0].ReadOnly = true; this.dgvMenu.Columns[1].ReadOnly = true; this.dgvMenu.Columns[2].ReadOnly = true;
            this.dgvMenu.Columns[0].Width = 65; this.dgvMenu.Columns[1].AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvMenu.Columns[2].Width = 85; this.dgvMenu.Columns[3].Width = 78;
            ConfigurarBoton(this.btnAgregarProducto, "Agregar producto", FontAwesome.Sharp.IconChar.CartPlus, System.Drawing.Color.FromArgb(37, 99, 235));
            this.btnAgregarProducto.Location = new System.Drawing.Point(348, 290); this.btnAgregarProducto.Size = new System.Drawing.Size(180, 38);
            this.btnAgregarProducto.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnAgregarProducto.Click += new System.EventHandler(this.btnAgregarProducto_Click);
            this.lblPedidoTitulo.Text = "Productos seleccionados";
            this.lblPedidoTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblPedidoTitulo.ForeColor = System.Drawing.Color.White;
            this.lblPedidoTitulo.Location = new System.Drawing.Point(18, 344); this.lblPedidoTitulo.AutoSize = true;
            this.dgvPedido.Location = new System.Drawing.Point(18, 376); this.dgvPedido.Size = new System.Drawing.Size(510, 220);
            this.dgvPedido.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dgvPedido.AllowUserToAddRows = false; this.dgvPedido.AllowUserToDeleteRows = false; this.dgvPedido.ReadOnly = true;
            this.dgvPedido.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgvPedido.MultiSelect = false;
            this.dgvPedido.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgvPedido.RowTemplate.Height = 30;
            this.dgvPedido.Columns.Add("colProductoPedido", "Producto"); this.dgvPedido.Columns.Add("colPrecioUnitario", "Precio unitario");
            this.dgvPedido.Columns.Add("colCantidadPedido", "Cantidad"); this.dgvPedido.Columns.Add("colTotalLinea", "Total");
            ConfigurarBoton(this.btnQuitarProducto, "Quitar producto", FontAwesome.Sharp.IconChar.Minus, System.Drawing.Color.FromArgb(239, 68, 68));
            this.btnQuitarProducto.Location = new System.Drawing.Point(348, 604); this.btnQuitarProducto.Size = new System.Drawing.Size(180, 38);
            this.btnQuitarProducto.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnQuitarProducto.Click += new System.EventHandler(this.btnQuitarProducto_Click);
            this.panelCentro.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblMenuTitulo, this.dgvMenu, this.btnAgregarProducto, this.lblPedidoTitulo, this.dgvPedido, this.btnQuitarProducto });

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(1146, 678);
            this.Controls.Add(this.panelCentro);
            this.Controls.Add(this.panelFactura);
            this.Controls.Add(this.panelCliente);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "UcRestaurante";
            this.ResumeLayout(false);
        }

        private void CrearTitulo(System.Windows.Forms.Control panel, string texto, int top)
        {
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            label.Text = texto; label.ForeColor = System.Drawing.Color.FromArgb(6, 182, 212);
            label.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            label.Location = new System.Drawing.Point(20, top); label.AutoSize = true; panel.Controls.Add(label);
        }
        private void CrearCampo(System.Windows.Forms.Control panel, string texto, System.Windows.Forms.Control control, int top)
        {
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            label.Text = texto; label.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            label.Location = new System.Drawing.Point(20, top); label.AutoSize = true;
            control.Location = new System.Drawing.Point(20, top + 19); control.Size = new System.Drawing.Size(260, 27);
            panel.Controls.Add(label); panel.Controls.Add(control);
        }
        private void ConfigurarBoton(FontAwesome.Sharp.IconButton boton, string texto, FontAwesome.Sharp.IconChar icono, System.Drawing.Color color)
        {
            boton.Text = "  " + texto; boton.IconChar = icono; boton.IconSize = 19; boton.IconColor = System.Drawing.Color.White;
            boton.ForeColor = System.Drawing.Color.White; boton.BackColor = color; boton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0; boton.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            boton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
        }
        private void ConfigurarBadge(System.Windows.Forms.Label label, string texto, System.Drawing.Color color, int left, int top, int width)
        {
            label.Text = texto; label.BackColor = color; label.ForeColor = System.Drawing.Color.White;
            label.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; label.Location = new System.Drawing.Point(left, top);
            label.Size = new System.Drawing.Size(width, 27);
        }
        private void CrearLineaFactura(System.Windows.Forms.Control panel, string texto, System.Windows.Forms.Label valor, string dato, int top)
        {
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            label.Text = texto; label.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            label.Location = new System.Drawing.Point(20, top); label.AutoSize = true;
            valor.Text = dato; valor.ForeColor = System.Drawing.Color.White; valor.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            valor.TextAlign = System.Drawing.ContentAlignment.MiddleRight; valor.Location = new System.Drawing.Point(165, top - 4); valor.Size = new System.Drawing.Size(115, 28);
            panel.Controls.Add(label); panel.Controls.Add(valor);
        }
    }
}
