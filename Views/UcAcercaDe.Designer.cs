namespace Proy1_Eq__Prob_02_05.Views
{
    partial class UcAcercaDe
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelMarca;
        private System.Windows.Forms.Label lblMonograma;
        private System.Windows.Forms.Label lblUniversidad;
        private System.Windows.Forms.Label lblFacultad;
        private System.Windows.Forms.Label lblProyecto;
        private System.Windows.Forms.Label lblAplicacion;
        private System.Windows.Forms.Panel panelInformacion;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDatos;
        private System.Windows.Forms.Label lblProblemas;
        private System.Windows.Forms.Label lblTecnologia;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMarca = new System.Windows.Forms.Panel();
            this.lblMonograma = new System.Windows.Forms.Label();
            this.lblUniversidad = new System.Windows.Forms.Label();
            this.lblFacultad = new System.Windows.Forms.Label();
            this.lblProyecto = new System.Windows.Forms.Label();
            this.lblAplicacion = new System.Windows.Forms.Label();
            this.panelInformacion = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDatos = new System.Windows.Forms.Label();
            this.lblProblemas = new System.Windows.Forms.Label();
            this.lblTecnologia = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.panelMarca.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.panelMarca.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMarca.Width = 390;
            this.lblMonograma.Text = "UTP"; this.lblMonograma.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMonograma.BackColor = System.Drawing.Color.FromArgb(37, 99, 235); this.lblMonograma.ForeColor = System.Drawing.Color.White;
            this.lblMonograma.Font = new System.Drawing.Font("Segoe UI Semibold", 26F, System.Drawing.FontStyle.Bold);
            this.lblMonograma.Location = new System.Drawing.Point(125, 55); this.lblMonograma.Size = new System.Drawing.Size(140, 140);
            this.lblUniversidad.Text = "Universidad Tecnológica\nde Panamá"; this.lblUniversidad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUniversidad.ForeColor = System.Drawing.Color.White; this.lblUniversidad.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblUniversidad.Location = new System.Drawing.Point(25, 220); this.lblUniversidad.Size = new System.Drawing.Size(340, 86);
            this.lblFacultad.Text = "Facultad de Ingeniería de\nSistemas Computacionales"; this.lblFacultad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFacultad.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225); this.lblFacultad.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblFacultad.Location = new System.Drawing.Point(25, 317); this.lblFacultad.Size = new System.Drawing.Size(340, 64);
            this.lblProyecto.Text = "LENGUAJE DE PROGRAMACIÓN I  •  PROYECTO N.° 1";
            this.lblProyecto.ForeColor = System.Drawing.Color.FromArgb(6, 182, 212); this.lblProyecto.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblProyecto.Location = new System.Drawing.Point(35, 430); this.lblProyecto.Size = new System.Drawing.Size(320, 30); this.lblProyecto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAplicacion.Text = "Sistema Académico de Notas y Restaurante";
            this.lblAplicacion.ForeColor = System.Drawing.Color.White; this.lblAplicacion.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblAplicacion.Location = new System.Drawing.Point(35, 470); this.lblAplicacion.Size = new System.Drawing.Size(320, 62); this.lblAplicacion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.panelMarca.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblMonograma, this.lblUniversidad, this.lblFacultad, this.lblProyecto, this.lblAplicacion });

            this.panelInformacion.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.panelInformacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitulo.Text = "Acerca del proyecto"; this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 25F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White; this.lblTitulo.Location = new System.Drawing.Point(45, 34); this.lblTitulo.AutoSize = true;
            this.lblDatos.Text = "INFORMACIÓN INSTITUCIONAL\n\nProfesora: Anna Araba de Ruiz\nEquipo: __\nIntegrantes:\n  • ______________________________\n  • ______________________________\n  • ______________________________";
            this.lblDatos.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225); this.lblDatos.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDatos.Location = new System.Drawing.Point(50, 100); this.lblDatos.Size = new System.Drawing.Size(520, 205);
            this.lblProblemas.Text = "PROBLEMAS SELECCIONADOS\n\n02  Procesamiento de notas de estudiantes\n05  Ventas de restaurante";
            this.lblProblemas.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225); this.lblProblemas.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblProblemas.Location = new System.Drawing.Point(50, 320); this.lblProblemas.Size = new System.Drawing.Size(520, 125);
            this.lblTecnologia.Text = "TECNOLOGÍA Y LIBRERÍAS\n\nVisual Studio 2022  •  Windows Forms  •  .NET Framework 4.8\nReaLTaiizor  •  MaterialSkin.2  •  MetroModernUI  •  FontAwesome.Sharp";
            this.lblTecnologia.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225); this.lblTecnologia.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTecnologia.Location = new System.Drawing.Point(50, 475); this.lblTecnologia.Size = new System.Drawing.Size(650, 120);
            this.panelInformacion.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblTitulo, this.lblDatos, this.lblProblemas, this.lblTecnologia });

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(1146, 678);
            this.Controls.Add(this.panelInformacion);
            this.Controls.Add(this.panelMarca);
            this.Name = "UcAcercaDe";
            this.ResumeLayout(false);
        }
    }
}
