namespace Proy1_Eq__Prob_02_05.Forms
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlMarca;
        private System.Windows.Forms.Label lblMonograma;
        private System.Windows.Forms.Label lblMarca;
        private FontAwesome.Sharp.IconButton btnInicio;
        private FontAwesome.Sharp.IconButton btnEstudiantes;
        private FontAwesome.Sharp.IconButton btnRestaurante;
        private FontAwesome.Sharp.IconButton btnReportes;
        private FontAwesome.Sharp.IconButton btnAcercaDe;
        private FontAwesome.Sharp.IconButton btnSalir;
        private System.Windows.Forms.Panel pnlBarraSuperior;
        private System.Windows.Forms.Label lblTituloVista;
        private System.Windows.Forms.Label lblContexto;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStripStatusLabel statusUsuario;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlMarca = new System.Windows.Forms.Panel();
            this.lblMonograma = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.btnInicio = new FontAwesome.Sharp.IconButton();
            this.btnEstudiantes = new FontAwesome.Sharp.IconButton();
            this.btnRestaurante = new FontAwesome.Sharp.IconButton();
            this.btnReportes = new FontAwesome.Sharp.IconButton();
            this.btnAcercaDe = new FontAwesome.Sharp.IconButton();
            this.btnSalir = new FontAwesome.Sharp.IconButton();
            this.pnlBarraSuperior = new System.Windows.Forms.Panel();
            this.lblTituloVista = new System.Windows.Forms.Label();
            this.lblContexto = new System.Windows.Forms.Label();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusUsuario = new System.Windows.Forms.ToolStripStatusLabel();
            this.SuspendLayout();

            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Width = 220;
            this.pnlMarca.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMarca.Height = 96;
            this.lblMonograma.Text = "SA";
            this.lblMonograma.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblMonograma.ForeColor = System.Drawing.Color.White;
            this.lblMonograma.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblMonograma.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMonograma.Location = new System.Drawing.Point(16, 22);
            this.lblMonograma.Size = new System.Drawing.Size(48, 48);
            this.lblMarca.Text = "Sistema\nAcadémico";
            this.lblMarca.ForeColor = System.Drawing.Color.White;
            this.lblMarca.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblMarca.Location = new System.Drawing.Point(76, 22);
            this.lblMarca.Size = new System.Drawing.Size(132, 52);
            this.pnlMarca.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblMonograma, this.lblMarca });
            ConfigurarBotonSidebar(this.btnInicio, "Inicio", FontAwesome.Sharp.IconChar.House, 96);
            ConfigurarBotonSidebar(this.btnEstudiantes, "Estudiantes", FontAwesome.Sharp.IconChar.GraduationCap, 148);
            ConfigurarBotonSidebar(this.btnRestaurante, "Restaurante", FontAwesome.Sharp.IconChar.Utensils, 200);
            ConfigurarBotonSidebar(this.btnReportes, "Reportes", FontAwesome.Sharp.IconChar.ChartLine, 252);
            ConfigurarBotonSidebar(this.btnAcercaDe, "Acerca de", FontAwesome.Sharp.IconChar.CircleInfo, 304);
            ConfigurarBotonSidebar(this.btnSalir, "Salir", FontAwesome.Sharp.IconChar.RightFromBracket, 670);
            this.btnSalir.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom;
            this.btnInicio.Click += new System.EventHandler(this.btnInicio_Click);
            this.btnEstudiantes.Click += new System.EventHandler(this.btnEstudiantes_Click);
            this.btnRestaurante.Click += new System.EventHandler(this.btnRestaurante_Click);
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);
            this.btnAcercaDe.Click += new System.EventHandler(this.btnAcercaDe_Click);
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            this.pnlSidebar.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnSalir, this.btnAcercaDe, this.btnReportes, this.btnRestaurante, this.btnEstudiantes, this.btnInicio, this.pnlMarca });

            this.pnlBarraSuperior.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlBarraSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBarraSuperior.Height = 68;
            this.lblTituloVista.Text = "Panel principal";
            this.lblTituloVista.ForeColor = System.Drawing.Color.White;
            this.lblTituloVista.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            this.lblTituloVista.Location = new System.Drawing.Point(24, 17);
            this.lblTituloVista.AutoSize = true;
            this.lblContexto.Text = "Lenguaje de Programación I  •  Proyecto N.° 1";
            this.lblContexto.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblContexto.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblContexto.Location = new System.Drawing.Point(760, 26);
            this.lblContexto.AutoSize = true;
            this.pnlBarraSuperior.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTituloVista, this.lblContexto });

            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Name = "pnlContenido";

            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.statusStrip.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.statusLabel, this.statusUsuario });
            this.statusLabel.Text = "Sistema listo";
            this.statusLabel.Spring = true;
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusUsuario.Text = "Usuario: Administrador";

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlBarraSuperior);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(1180, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Académico de Notas y Restaurante";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void ConfigurarBotonSidebar(FontAwesome.Sharp.IconButton boton, string texto, FontAwesome.Sharp.IconChar icono, int top)
        {
            boton.Text = "  " + texto;
            boton.IconChar = icono;
            boton.IconColor = System.Drawing.Color.FromArgb(203, 213, 225);
            boton.IconSize = 20;
            boton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            boton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            boton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            boton.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            boton.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            boton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Location = new System.Drawing.Point(0, top);
            boton.Size = new System.Drawing.Size(220, 50);
            boton.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            boton.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
        }
    }
}
