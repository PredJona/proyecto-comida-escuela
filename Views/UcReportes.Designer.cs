namespace Proy1_Eq__Prob_02_05.Views
{
    partial class UcReportes
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelCabecera;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDescripcion;
        private FontAwesome.Sharp.IconButton btnExportar;
        private FontAwesome.Sharp.IconButton btnImprimir;
        private System.Windows.Forms.TabControl tabReportes;
        private System.Windows.Forms.TabPage tabEstudiantes;
        private System.Windows.Forms.TabPage tabRestaurante;
        private System.Windows.Forms.DataGridView dgvReporteEstudiantes;
        private System.Windows.Forms.TableLayoutPanel tablaResumenEstudiantes;
        private System.Windows.Forms.Label lblPromedioGeneral;
        private System.Windows.Forms.Label lblPromedioAlto;
        private System.Windows.Forms.Label lblPromedioBajo;
        private System.Windows.Forms.DataGridView dgvFacturas;
        private System.Windows.Forms.DataGridView dgvVentasDia;
        private System.Windows.Forms.Label lblVentasDiaTitulo;
        private System.Windows.Forms.TableLayoutPanel tablaResumenRestaurante;
        private System.Windows.Forms.Label lblTotalPeriodo;
        private System.Windows.Forms.Label lblClientesAtendidos;
        private System.Windows.Forms.Label lblDescuentosAplicados;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelCabecera = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.btnExportar = new FontAwesome.Sharp.IconButton();
            this.btnImprimir = new FontAwesome.Sharp.IconButton();
            this.tabReportes = new System.Windows.Forms.TabControl();
            this.tabEstudiantes = new System.Windows.Forms.TabPage();
            this.tabRestaurante = new System.Windows.Forms.TabPage();
            this.dgvReporteEstudiantes = new System.Windows.Forms.DataGridView();
            this.tablaResumenEstudiantes = new System.Windows.Forms.TableLayoutPanel();
            this.lblPromedioGeneral = new System.Windows.Forms.Label();
            this.lblPromedioAlto = new System.Windows.Forms.Label();
            this.lblPromedioBajo = new System.Windows.Forms.Label();
            this.dgvFacturas = new System.Windows.Forms.DataGridView();
            this.dgvVentasDia = new System.Windows.Forms.DataGridView();
            this.lblVentasDiaTitulo = new System.Windows.Forms.Label();
            this.tablaResumenRestaurante = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotalPeriodo = new System.Windows.Forms.Label();
            this.lblClientesAtendidos = new System.Windows.Forms.Label();
            this.lblDescuentosAplicados = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.panelCabecera.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCabecera.Height = 72;
            this.lblTitulo.Text = "Reportes del Sistema";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(22, 8); this.lblTitulo.AutoSize = true;
            this.lblDescripcion.Text = "Consolidado académico y comercial";
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblDescripcion.Location = new System.Drawing.Point(26, 45); this.lblDescripcion.AutoSize = true;
            ConfigurarBoton(this.btnExportar, "Exportar", FontAwesome.Sharp.IconChar.FileExport, System.Drawing.Color.FromArgb(37, 99, 235));
            this.btnExportar.Location = new System.Drawing.Point(850, 15); this.btnExportar.Size = new System.Drawing.Size(130, 40);
            this.btnExportar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            ConfigurarBoton(this.btnImprimir, "Imprimir", FontAwesome.Sharp.IconChar.Print, System.Drawing.Color.FromArgb(6, 182, 212));
            this.btnImprimir.Location = new System.Drawing.Point(990, 15); this.btnImprimir.Size = new System.Drawing.Size(130, 40);
            this.btnImprimir.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            this.panelCabecera.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTitulo, this.lblDescripcion, this.btnExportar, this.btnImprimir });

            this.tabReportes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReportes.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabReportes.Controls.Add(this.tabEstudiantes);
            this.tabReportes.Controls.Add(this.tabRestaurante);
            this.tabReportes.SelectedIndex = 0;
            this.tabEstudiantes.Text = "  Reporte de estudiantes  ";
            this.tabEstudiantes.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.tabEstudiantes.Padding = new System.Windows.Forms.Padding(24);
            this.tabRestaurante.Text = "  Reporte de restaurante  ";
            this.tabRestaurante.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.tabRestaurante.Padding = new System.Windows.Forms.Padding(24);

            this.dgvReporteEstudiantes.Location = new System.Drawing.Point(24, 24);
            this.dgvReporteEstudiantes.Size = new System.Drawing.Size(1070, 350);
            this.dgvReporteEstudiantes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dgvReporteEstudiantes.AllowUserToAddRows = false; this.dgvReporteEstudiantes.ReadOnly = true;
            this.dgvReporteEstudiantes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReporteEstudiantes.RowTemplate.Height = 30;
            this.dgvReporteEstudiantes.Columns.Add("repNombre", "Nombre"); this.dgvReporteEstudiantes.Columns.Add("repApellido", "Apellido");
            this.dgvReporteEstudiantes.Columns.Add("repPromedio", "Promedio"); this.dgvReporteEstudiantes.Columns.Add("repDesviacion", "Desviación");
            this.dgvReporteEstudiantes.Columns.Add("repEstado", "Estado");
            this.tablaResumenEstudiantes.Location = new System.Drawing.Point(24, 394);
            this.tablaResumenEstudiantes.Size = new System.Drawing.Size(1070, 145);
            this.tablaResumenEstudiantes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.tablaResumenEstudiantes.ColumnCount = 3;
            for (int i = 0; i < 3; i++) this.tablaResumenEstudiantes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            CrearCard(this.tablaResumenEstudiantes, this.lblPromedioGeneral, "Promedio general", "0.00", 0, System.Drawing.Color.FromArgb(6, 182, 212));
            CrearCard(this.tablaResumenEstudiantes, this.lblPromedioAlto, "Promedio más alto", "0.00", 1, System.Drawing.Color.FromArgb(34, 197, 94));
            CrearCard(this.tablaResumenEstudiantes, this.lblPromedioBajo, "Promedio más bajo", "0.00", 2, System.Drawing.Color.FromArgb(250, 204, 21));
            this.tabEstudiantes.Controls.AddRange(new System.Windows.Forms.Control[] { this.dgvReporteEstudiantes, this.tablaResumenEstudiantes });

            this.dgvFacturas.Location = new System.Drawing.Point(24, 24); this.dgvFacturas.Size = new System.Drawing.Size(700, 325);
            this.dgvFacturas.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dgvFacturas.AllowUserToAddRows = false; this.dgvFacturas.ReadOnly = true;
            this.dgvFacturas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgvFacturas.RowTemplate.Height = 30;
            this.dgvFacturas.Columns.Add("facDia", "Día"); this.dgvFacturas.Columns.Add("facNumero", "Factura"); this.dgvFacturas.Columns.Add("facCliente", "Cliente");
            this.dgvFacturas.Columns.Add("facSubtotal", "Subtotal"); this.dgvFacturas.Columns.Add("facDescuento", "Descuento"); this.dgvFacturas.Columns.Add("facTotal", "Total");
            this.lblVentasDiaTitulo.Text = "Total vendido por día"; this.lblVentasDiaTitulo.ForeColor = System.Drawing.Color.White;
            this.lblVentasDiaTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblVentasDiaTitulo.Location = new System.Drawing.Point(750, 24); this.lblVentasDiaTitulo.AutoSize = true;
            this.lblVentasDiaTitulo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dgvVentasDia.Location = new System.Drawing.Point(750, 62); this.dgvVentasDia.Size = new System.Drawing.Size(344, 287);
            this.dgvVentasDia.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dgvVentasDia.AllowUserToAddRows = false; this.dgvVentasDia.ReadOnly = true;
            this.dgvVentasDia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVentasDia.Columns.Add("ventaDia", "Día"); this.dgvVentasDia.Columns.Add("ventaClientes", "Clientes"); this.dgvVentasDia.Columns.Add("ventaTotal", "Total");
            this.tablaResumenRestaurante.Location = new System.Drawing.Point(24, 373); this.tablaResumenRestaurante.Size = new System.Drawing.Size(1070, 166);
            this.tablaResumenRestaurante.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.tablaResumenRestaurante.ColumnCount = 3;
            for (int i = 0; i < 3; i++) this.tablaResumenRestaurante.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            CrearCard(this.tablaResumenRestaurante, this.lblTotalPeriodo, "Total general del periodo", "$0.00", 0, System.Drawing.Color.FromArgb(34, 197, 94));
            CrearCard(this.tablaResumenRestaurante, this.lblClientesAtendidos, "Clientes atendidos", "0", 1, System.Drawing.Color.FromArgb(37, 99, 235));
            CrearCard(this.tablaResumenRestaurante, this.lblDescuentosAplicados, "Descuentos aplicados", "$0.00", 2, System.Drawing.Color.FromArgb(250, 204, 21));
            this.tabRestaurante.Controls.AddRange(new System.Windows.Forms.Control[] { this.dgvFacturas, this.lblVentasDiaTitulo, this.dgvVentasDia, this.tablaResumenRestaurante });

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(1146, 678);
            this.Controls.Add(this.tabReportes);
            this.Controls.Add(this.panelCabecera);
            this.MinimumSize = new System.Drawing.Size(950, 620);
            this.Name = "UcReportes";
            this.ResumeLayout(false);
        }

        private void ConfigurarBoton(FontAwesome.Sharp.IconButton boton, string texto, FontAwesome.Sharp.IconChar icono, System.Drawing.Color color)
        {
            boton.Text = "  " + texto; boton.IconChar = icono; boton.IconSize = 18; boton.IconColor = System.Drawing.Color.White;
            boton.ForeColor = System.Drawing.Color.White; boton.BackColor = color; boton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0; boton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
        }
        private void CrearCard(System.Windows.Forms.TableLayoutPanel tabla, System.Windows.Forms.Label valor, string titulo, string dato, int columna, System.Drawing.Color color)
        {
            System.Windows.Forms.Panel panel = new System.Windows.Forms.Panel(); panel.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            panel.Dock = System.Windows.Forms.DockStyle.Fill; panel.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            System.Windows.Forms.Label etiqueta = new System.Windows.Forms.Label(); etiqueta.Text = titulo;
            etiqueta.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225); etiqueta.Dock = System.Windows.Forms.DockStyle.Top;
            etiqueta.Height = 58; etiqueta.Padding = new System.Windows.Forms.Padding(18, 22, 10, 0);
            valor.Text = dato; valor.ForeColor = color; valor.Font = new System.Drawing.Font("Segoe UI Semibold", 23F, System.Drawing.FontStyle.Bold);
            valor.Location = new System.Drawing.Point(20, 63); valor.AutoSize = true;
            panel.Controls.AddRange(new System.Windows.Forms.Control[] { etiqueta, valor }); tabla.Controls.Add(panel, columna, 0);
        }
    }
}
