namespace Proy1_Eq__Prob_02_05.Views
{
    partial class UcDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.TableLayoutPanel tablaResumen;
        private System.Windows.Forms.Panel cardEstudiantes;
        private System.Windows.Forms.Panel cardPromedio;
        private System.Windows.Forms.Panel cardFacturas;
        private System.Windows.Forms.Panel cardVentas;
        private System.Windows.Forms.Label lblTotalEstudiantes;
        private System.Windows.Forms.Label lblPromedioGeneral;
        private System.Windows.Forms.Label lblTotalFacturas;
        private System.Windows.Forms.Label lblTotalVentas;
        private System.Windows.Forms.TableLayoutPanel tablaModulos;
        private System.Windows.Forms.Panel panelModuloEstudiantes;
        private System.Windows.Forms.Panel panelModuloRestaurante;
        private System.Windows.Forms.Label lblModuloEstudiantes;
        private System.Windows.Forms.Label lblDescEstudiantes;
        private System.Windows.Forms.Label lblModuloRestaurante;
        private System.Windows.Forms.Label lblDescRestaurante;
        private FontAwesome.Sharp.IconButton btnAbrirEstudiantes;
        private FontAwesome.Sharp.IconButton btnAbrirRestaurante;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.tablaResumen = new System.Windows.Forms.TableLayoutPanel();
            this.cardEstudiantes = new System.Windows.Forms.Panel();
            this.cardPromedio = new System.Windows.Forms.Panel();
            this.cardFacturas = new System.Windows.Forms.Panel();
            this.cardVentas = new System.Windows.Forms.Panel();
            this.lblTotalEstudiantes = new System.Windows.Forms.Label();
            this.lblPromedioGeneral = new System.Windows.Forms.Label();
            this.lblTotalFacturas = new System.Windows.Forms.Label();
            this.lblTotalVentas = new System.Windows.Forms.Label();
            this.tablaModulos = new System.Windows.Forms.TableLayoutPanel();
            this.panelModuloEstudiantes = new System.Windows.Forms.Panel();
            this.panelModuloRestaurante = new System.Windows.Forms.Panel();
            this.lblModuloEstudiantes = new System.Windows.Forms.Label();
            this.lblDescEstudiantes = new System.Windows.Forms.Label();
            this.lblModuloRestaurante = new System.Windows.Forms.Label();
            this.lblDescRestaurante = new System.Windows.Forms.Label();
            this.btnAbrirEstudiantes = new FontAwesome.Sharp.IconButton();
            this.btnAbrirRestaurante = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();

            this.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.Padding = new System.Windows.Forms.Padding(24);
            this.lblBienvenida.Text = "Bienvenido al centro de operaciones";
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI Semibold", 21F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.White;
            this.lblBienvenida.Location = new System.Drawing.Point(26, 22);
            this.lblBienvenida.AutoSize = true;
            this.lblSubtitulo.Text = "Administre notas académicas y ventas del restaurante desde una sola ventana.";
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblSubtitulo.Location = new System.Drawing.Point(30, 64);
            this.lblSubtitulo.AutoSize = true;

            this.tablaResumen.Location = new System.Drawing.Point(28, 102);
            this.tablaResumen.Size = new System.Drawing.Size(1090, 125);
            this.tablaResumen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tablaResumen.ColumnCount = 4;
            this.tablaResumen.RowCount = 1;
            for (int i = 0; i < 4; i++) this.tablaResumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            ConfigurarCard(this.cardEstudiantes, this.lblTotalEstudiantes, "Estudiantes registrados", "0", System.Drawing.Color.FromArgb(37, 99, 235));
            ConfigurarCard(this.cardPromedio, this.lblPromedioGeneral, "Promedio general", "0.00", System.Drawing.Color.FromArgb(6, 182, 212));
            ConfigurarCard(this.cardFacturas, this.lblTotalFacturas, "Facturas generadas", "0", System.Drawing.Color.FromArgb(34, 197, 94));
            ConfigurarCard(this.cardVentas, this.lblTotalVentas, "Total de ventas", "$0.00", System.Drawing.Color.FromArgb(250, 204, 21));
            this.tablaResumen.Controls.Add(this.cardEstudiantes, 0, 0);
            this.tablaResumen.Controls.Add(this.cardPromedio, 1, 0);
            this.tablaResumen.Controls.Add(this.cardFacturas, 2, 0);
            this.tablaResumen.Controls.Add(this.cardVentas, 3, 0);

            this.tablaModulos.Location = new System.Drawing.Point(28, 253);
            this.tablaModulos.Size = new System.Drawing.Size(1090, 365);
            this.tablaModulos.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tablaModulos.ColumnCount = 2;
            this.tablaModulos.RowCount = 1;
            this.tablaModulos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tablaModulos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.panelModuloEstudiantes.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelModuloEstudiantes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelModuloEstudiantes.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.panelModuloRestaurante.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.panelModuloRestaurante.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelModuloRestaurante.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            ConfigurarModulo(this.panelModuloEstudiantes, this.lblModuloEstudiantes, this.lblDescEstudiantes, this.btnAbrirEstudiantes,
                "Módulo de Estudiantes", "Registre cinco notas, revise promedios, desviaciones y extremos del grupo.", "Abrir estudiantes", FontAwesome.Sharp.IconChar.GraduationCap, System.Drawing.Color.FromArgb(37, 99, 235));
            ConfigurarModulo(this.panelModuloRestaurante, this.lblModuloRestaurante, this.lblDescRestaurante, this.btnAbrirRestaurante,
                "Módulo de Restaurante", "Gestione menú, pedidos, promociones, facturas y totales diarios.", "Abrir restaurante", FontAwesome.Sharp.IconChar.Utensils, System.Drawing.Color.FromArgb(6, 182, 212));
            this.btnAbrirEstudiantes.Click += new System.EventHandler(this.btnAbrirEstudiantes_Click);
            this.btnAbrirRestaurante.Click += new System.EventHandler(this.btnAbrirRestaurante_Click);
            this.tablaModulos.Controls.Add(this.panelModuloEstudiantes, 0, 0);
            this.tablaModulos.Controls.Add(this.panelModuloRestaurante, 1, 0);

            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblBienvenida, this.lblSubtitulo, this.tablaResumen, this.tablaModulos });
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Name = "UcDashboard";
            this.Size = new System.Drawing.Size(1146, 678);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void ConfigurarCard(System.Windows.Forms.Panel panel, System.Windows.Forms.Label valor, string titulo, string dato, System.Drawing.Color color)
        {
            panel.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            panel.Dock = System.Windows.Forms.DockStyle.Fill;
            panel.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            System.Windows.Forms.Label etiqueta = new System.Windows.Forms.Label();
            etiqueta.Text = titulo;
            etiqueta.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            etiqueta.Location = new System.Drawing.Point(18, 18);
            etiqueta.AutoSize = true;
            valor.Text = dato;
            valor.ForeColor = color;
            valor.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            valor.Location = new System.Drawing.Point(16, 48);
            valor.AutoSize = true;
            panel.Controls.AddRange(new System.Windows.Forms.Control[] { etiqueta, valor });
        }

        private void ConfigurarModulo(System.Windows.Forms.Panel panel, System.Windows.Forms.Label titulo, System.Windows.Forms.Label descripcion,
            FontAwesome.Sharp.IconButton boton, string textoTitulo, string textoDescripcion, string textoBoton,
            FontAwesome.Sharp.IconChar icono, System.Drawing.Color color)
        {
            titulo.Text = textoTitulo;
            titulo.ForeColor = System.Drawing.Color.White;
            titulo.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            titulo.Location = new System.Drawing.Point(28, 35);
            titulo.AutoSize = true;
            descripcion.Text = textoDescripcion;
            descripcion.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            descripcion.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            descripcion.Location = new System.Drawing.Point(30, 92);
            descripcion.Size = new System.Drawing.Size(430, 65);
            boton.Text = "  " + textoBoton;
            boton.IconChar = icono;
            boton.IconSize = 20;
            boton.IconColor = System.Drawing.Color.White;
            boton.ForeColor = System.Drawing.Color.White;
            boton.BackColor = color;
            boton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Location = new System.Drawing.Point(32, 235);
            boton.Size = new System.Drawing.Size(205, 46);
            boton.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            boton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            panel.Controls.AddRange(new System.Windows.Forms.Control[] { titulo, descripcion, boton });
        }
    }
}
