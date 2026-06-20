namespace Proy1_Eq__Prob_02_05.Views
{
    partial class UcEstudiantes
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelEntrada;
        private System.Windows.Forms.Label lblDatosCurso;
        private System.Windows.Forms.Label lblCurso;
        private System.Windows.Forms.Label lblGrupo;
        private System.Windows.Forms.TextBox txtCurso;
        private System.Windows.Forms.TextBox txtGrupo;
        private System.Windows.Forms.Label lblDatosEstudiante;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.TextBox txtNombreEstudiante;
        private System.Windows.Forms.TextBox txtApellidoEstudiante;
        private System.Windows.Forms.Label lblNotas;
        private System.Windows.Forms.Label lblNota1;
        private System.Windows.Forms.Label lblNota2;
        private System.Windows.Forms.Label lblNota3;
        private System.Windows.Forms.Label lblNota4;
        private System.Windows.Forms.Label lblNota5;
        private System.Windows.Forms.NumericUpDown nudNota1;
        private System.Windows.Forms.NumericUpDown nudNota2;
        private System.Windows.Forms.NumericUpDown nudNota3;
        private System.Windows.Forms.NumericUpDown nudNota4;
        private System.Windows.Forms.NumericUpDown nudNota5;
        private FontAwesome.Sharp.IconButton btnAgregarEstudiante;
        private FontAwesome.Sharp.IconButton btnCalcular;
        private FontAwesome.Sharp.IconButton btnLimpiar;
        private FontAwesome.Sharp.IconButton btnEliminar;
        private FontAwesome.Sharp.IconButton btnDatosPrueba;
        private System.Windows.Forms.Panel panelPrincipal;
        private System.Windows.Forms.DataGridView dgvEstudiantes;
        private System.Windows.Forms.TableLayoutPanel tablaResumen;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Panel cardPromedio;
        private System.Windows.Forms.Panel cardAlto;
        private System.Windows.Forms.Panel cardEstudianteAlto;
        private System.Windows.Forms.Panel cardBajo;
        private System.Windows.Forms.Panel cardEstudianteBajo;
        private System.Windows.Forms.Label lblTotalEstudiantesValor;
        private System.Windows.Forms.Label lblPromedioGeneralValor;
        private System.Windows.Forms.Label lblPromedioAltoValor;
        private System.Windows.Forms.Label lblEstudianteAltoValor;
        private System.Windows.Forms.Label lblPromedioBajoValor;
        private System.Windows.Forms.Label lblEstudianteBajoValor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelEntrada = new System.Windows.Forms.Panel();
            this.lblDatosCurso = new System.Windows.Forms.Label();
            this.lblCurso = new System.Windows.Forms.Label();
            this.lblGrupo = new System.Windows.Forms.Label();
            this.txtCurso = new System.Windows.Forms.TextBox();
            this.txtGrupo = new System.Windows.Forms.TextBox();
            this.lblDatosEstudiante = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.txtNombreEstudiante = new System.Windows.Forms.TextBox();
            this.txtApellidoEstudiante = new System.Windows.Forms.TextBox();
            this.lblNotas = new System.Windows.Forms.Label();
            this.lblNota1 = new System.Windows.Forms.Label();
            this.lblNota2 = new System.Windows.Forms.Label();
            this.lblNota3 = new System.Windows.Forms.Label();
            this.lblNota4 = new System.Windows.Forms.Label();
            this.lblNota5 = new System.Windows.Forms.Label();
            this.nudNota1 = new System.Windows.Forms.NumericUpDown();
            this.nudNota2 = new System.Windows.Forms.NumericUpDown();
            this.nudNota3 = new System.Windows.Forms.NumericUpDown();
            this.nudNota4 = new System.Windows.Forms.NumericUpDown();
            this.nudNota5 = new System.Windows.Forms.NumericUpDown();
            this.btnAgregarEstudiante = new FontAwesome.Sharp.IconButton();
            this.btnCalcular = new FontAwesome.Sharp.IconButton();
            this.btnLimpiar = new FontAwesome.Sharp.IconButton();
            this.btnEliminar = new FontAwesome.Sharp.IconButton();
            this.btnDatosPrueba = new FontAwesome.Sharp.IconButton();
            this.panelPrincipal = new System.Windows.Forms.Panel();
            this.dgvEstudiantes = new System.Windows.Forms.DataGridView();
            this.tablaResumen = new System.Windows.Forms.TableLayoutPanel();
            this.cardTotal = new System.Windows.Forms.Panel();
            this.cardPromedio = new System.Windows.Forms.Panel();
            this.cardAlto = new System.Windows.Forms.Panel();
            this.cardEstudianteAlto = new System.Windows.Forms.Panel();
            this.cardBajo = new System.Windows.Forms.Panel();
            this.cardEstudianteBajo = new System.Windows.Forms.Panel();
            this.lblTotalEstudiantesValor = new System.Windows.Forms.Label();
            this.lblPromedioGeneralValor = new System.Windows.Forms.Label();
            this.lblPromedioAltoValor = new System.Windows.Forms.Label();
            this.lblEstudianteAltoValor = new System.Windows.Forms.Label();
            this.lblPromedioBajoValor = new System.Windows.Forms.Label();
            this.lblEstudianteBajoValor = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.panelEntrada.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.panelEntrada.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelEntrada.Width = 300;
            this.panelEntrada.Padding = new System.Windows.Forms.Padding(20);
            ConfigurarSeccion(this.lblDatosCurso, "DATOS DEL CURSO", 16);
            ConfigurarEtiqueta(this.lblCurso, "Nombre del curso", 45, 20);
            ConfigurarTexto(this.txtCurso, 64, 20, 260);
            this.txtCurso.Text = "Lenguaje de Programación I";
            ConfigurarEtiqueta(this.lblGrupo, "Grupo", 99, 20);
            ConfigurarTexto(this.txtGrupo, 118, 20, 260);
            ConfigurarSeccion(this.lblDatosEstudiante, "DATOS DEL ESTUDIANTE", 158);
            ConfigurarEtiqueta(this.lblNombre, "Nombre", 187, 20);
            ConfigurarTexto(this.txtNombreEstudiante, 206, 20, 260);
            ConfigurarEtiqueta(this.lblApellido, "Apellido", 241, 20);
            ConfigurarTexto(this.txtApellidoEstudiante, 260, 20, 260);
            ConfigurarSeccion(this.lblNotas, "NOTAS DE EXÁMENES (0–100)", 302);
            ConfigurarNota(this.lblNota1, this.nudNota1, "Nota 1", 331, 20);
            ConfigurarNota(this.lblNota2, this.nudNota2, "Nota 2", 331, 155);
            ConfigurarNota(this.lblNota3, this.nudNota3, "Nota 3", 382, 20);
            ConfigurarNota(this.lblNota4, this.nudNota4, "Nota 4", 382, 155);
            ConfigurarNota(this.lblNota5, this.nudNota5, "Nota 5", 433, 20);
            ConfigurarBoton(this.btnAgregarEstudiante, "Agregar estudiante", FontAwesome.Sharp.IconChar.UserPlus, System.Drawing.Color.FromArgb(37, 99, 235));
            this.btnAgregarEstudiante.Location = new System.Drawing.Point(20, 493);
            this.btnAgregarEstudiante.Size = new System.Drawing.Size(260, 38);
            ConfigurarBoton(this.btnCalcular, "Calcular promedios", FontAwesome.Sharp.IconChar.Calculator, System.Drawing.Color.FromArgb(6, 182, 212));
            this.btnCalcular.Location = new System.Drawing.Point(20, 537);
            this.btnCalcular.Size = new System.Drawing.Size(260, 38);
            ConfigurarBoton(this.btnDatosPrueba, "Cargar datos de prueba", FontAwesome.Sharp.IconChar.Flask, System.Drawing.Color.FromArgb(71, 85, 105));
            this.btnDatosPrueba.Location = new System.Drawing.Point(20, 581);
            this.btnDatosPrueba.Size = new System.Drawing.Size(260, 38);
            ConfigurarBoton(this.btnLimpiar, "Limpiar", FontAwesome.Sharp.IconChar.Broom, System.Drawing.Color.FromArgb(71, 85, 105));
            this.btnLimpiar.Location = new System.Drawing.Point(20, 625);
            this.btnLimpiar.Size = new System.Drawing.Size(125, 38);
            ConfigurarBoton(this.btnEliminar, "Eliminar", FontAwesome.Sharp.IconChar.Trash, System.Drawing.Color.FromArgb(239, 68, 68));
            this.btnEliminar.Location = new System.Drawing.Point(155, 625);
            this.btnEliminar.Size = new System.Drawing.Size(125, 38);
            this.btnAgregarEstudiante.Click += new System.EventHandler(this.btnAgregarEstudiante_Click);
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            this.btnDatosPrueba.Click += new System.EventHandler(this.btnDatosPrueba_Click);
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            this.panelEntrada.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblDatosCurso, this.lblCurso, this.txtCurso, this.lblGrupo, this.txtGrupo,
                this.lblDatosEstudiante, this.lblNombre, this.txtNombreEstudiante, this.lblApellido, this.txtApellidoEstudiante, this.lblNotas,
                this.lblNota1, this.nudNota1, this.lblNota2, this.nudNota2, this.lblNota3, this.nudNota3, this.lblNota4, this.nudNota4, this.lblNota5, this.nudNota5,
                this.btnAgregarEstudiante, this.btnCalcular, this.btnDatosPrueba, this.btnLimpiar, this.btnEliminar });

            this.panelPrincipal.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(24);
            this.dgvEstudiantes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEstudiantes.AllowUserToAddRows = false;
            this.dgvEstudiantes.AllowUserToDeleteRows = false;
            this.dgvEstudiantes.ReadOnly = true;
            this.dgvEstudiantes.MultiSelect = false;
            this.dgvEstudiantes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEstudiantes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEstudiantes.RowTemplate.Height = 30;
            string[] encabezados = { "N°", "Nombre", "Apellido", "Nota 1", "Nota 2", "Nota 3", "Nota 4", "Nota 5", "Promedio", "Desviación", "Estado" };
            string[] nombres = { "colNumero", "colNombre", "colApellido", "colNota1", "colNota2", "colNota3", "colNota4", "colNota5", "colPromedio", "colDesviacion", "colEstado" };
            for (int i = 0; i < encabezados.Length; i++) this.dgvEstudiantes.Columns.Add(nombres[i], encabezados[i]);

            this.tablaResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tablaResumen.Height = 250;
            this.tablaResumen.ColumnCount = 3;
            this.tablaResumen.RowCount = 2;
            for (int i = 0; i < 3; i++) this.tablaResumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.tablaResumen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tablaResumen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            ConfigurarCard(this.cardTotal, this.lblTotalEstudiantesValor, "Total de estudiantes", "0", System.Drawing.Color.FromArgb(37, 99, 235));
            ConfigurarCard(this.cardPromedio, this.lblPromedioGeneralValor, "Promedio general de la clase", "0.00", System.Drawing.Color.FromArgb(6, 182, 212));
            ConfigurarCard(this.cardAlto, this.lblPromedioAltoValor, "Promedio más alto", "0.00", System.Drawing.Color.FromArgb(34, 197, 94));
            ConfigurarCard(this.cardEstudianteAlto, this.lblEstudianteAltoValor, "Estudiante con promedio más alto", "—", System.Drawing.Color.FromArgb(34, 197, 94));
            ConfigurarCard(this.cardBajo, this.lblPromedioBajoValor, "Promedio más bajo", "0.00", System.Drawing.Color.FromArgb(250, 204, 21));
            ConfigurarCard(this.cardEstudianteBajo, this.lblEstudianteBajoValor, "Estudiante con promedio más bajo", "—", System.Drawing.Color.FromArgb(250, 204, 21));
            this.tablaResumen.Controls.Add(this.cardTotal, 0, 0);
            this.tablaResumen.Controls.Add(this.cardPromedio, 1, 0);
            this.tablaResumen.Controls.Add(this.cardAlto, 2, 0);
            this.tablaResumen.Controls.Add(this.cardEstudianteAlto, 0, 1);
            this.tablaResumen.Controls.Add(this.cardBajo, 1, 1);
            this.tablaResumen.Controls.Add(this.cardEstudianteBajo, 2, 1);
            this.panelPrincipal.Controls.AddRange(new System.Windows.Forms.Control[] { this.dgvEstudiantes, this.tablaResumen });

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(1146, 678);
            this.Controls.Add(this.panelPrincipal);
            this.Controls.Add(this.panelEntrada);
            this.Name = "UcEstudiantes";
            this.MinimumSize = new System.Drawing.Size(900, 650);
            this.ResumeLayout(false);
        }

        private void ConfigurarSeccion(System.Windows.Forms.Label label, string texto, int top)
        {
            label.Text = texto; label.ForeColor = System.Drawing.Color.FromArgb(6, 182, 212);
            label.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            label.Location = new System.Drawing.Point(25, top); label.AutoSize = true;
        }
        private void ConfigurarEtiqueta(System.Windows.Forms.Label label, string texto, int top, int left)
        {
            label.Text = texto; label.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            label.Location = new System.Drawing.Point(left, top); label.AutoSize = true;
        }
        private void ConfigurarTexto(System.Windows.Forms.TextBox textBox, int top, int left, int ancho)
        {
            textBox.Location = new System.Drawing.Point(left, top); textBox.Size = new System.Drawing.Size(ancho, 28);
            textBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        }
        private void ConfigurarNota(System.Windows.Forms.Label label, System.Windows.Forms.NumericUpDown control, string texto, int top, int left)
        {
            ConfigurarEtiqueta(label, texto, top, left);
            control.Location = new System.Drawing.Point(left, top + 18); control.Size = new System.Drawing.Size(125, 26);
            control.Minimum = 0; control.Maximum = 100; control.DecimalPlaces = 2;
        }
        private void ConfigurarBoton(FontAwesome.Sharp.IconButton boton, string texto, FontAwesome.Sharp.IconChar icono, System.Drawing.Color color)
        {
            boton.Text = "  " + texto; boton.IconChar = icono; boton.IconSize = 19;
            boton.IconColor = System.Drawing.Color.White; boton.ForeColor = System.Drawing.Color.White;
            boton.BackColor = color; boton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0; boton.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            boton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
        }
        private void ConfigurarCard(System.Windows.Forms.Panel panel, System.Windows.Forms.Label valor, string titulo, string dato, System.Drawing.Color color)
        {
            panel.BackColor = System.Drawing.Color.FromArgb(30, 41, 59); panel.Dock = System.Windows.Forms.DockStyle.Fill;
            panel.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            System.Windows.Forms.Label etiqueta = new System.Windows.Forms.Label();
            etiqueta.Text = titulo; etiqueta.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            etiqueta.Dock = System.Windows.Forms.DockStyle.Top; etiqueta.Height = 48;
            etiqueta.Padding = new System.Windows.Forms.Padding(18, 16, 10, 0);
            valor.Text = dato; valor.ForeColor = color; valor.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            valor.Location = new System.Drawing.Point(17, 50); valor.AutoSize = true;
            panel.Controls.AddRange(new System.Windows.Forms.Control[] { etiqueta, valor });
        }
    }
}
