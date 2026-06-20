using System;
using System.Windows.Forms;
using Proy1_Eq__Prob_02_05.Utils;
using Proy1_Eq__Prob_02_05.Views;

namespace Proy1_Eq__Prob_02_05.Forms
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            TemaApp.PrepararFormulario(this);
            CargarDashboard();
        }

        private void CargarVista(UserControl vista)
        {
            foreach (Control control in pnlContenido.Controls) control.Dispose();
            pnlContenido.Controls.Clear();
            vista.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(vista);
            vista.BringToFront();
            statusLabel.Text = "Vista activa: " + lblTituloVista.Text;
        }

        private void CargarDashboard()
        {
            lblTituloVista.Text = "Panel principal";
            UcDashboard vista = new UcDashboard();
            vista.AbrirEstudiantesSolicitado += delegate { CargarEstudiantes(); };
            vista.AbrirRestauranteSolicitado += delegate { CargarRestaurante(); };
            CargarVista(vista);
        }

        private void CargarEstudiantes()
        {
            lblTituloVista.Text = "Procesamiento de notas";
            CargarVista(new UcEstudiantes());
        }

        private void CargarRestaurante()
        {
            lblTituloVista.Text = "Ventas del restaurante";
            CargarVista(new UcRestaurante());
        }

        private void btnInicio_Click(object sender, EventArgs e) { CargarDashboard(); }
        private void btnEstudiantes_Click(object sender, EventArgs e) { CargarEstudiantes(); }
        private void btnRestaurante_Click(object sender, EventArgs e) { CargarRestaurante(); }
        private void btnReportes_Click(object sender, EventArgs e) { lblTituloVista.Text = "Reportes del sistema"; CargarVista(new UcReportes()); }
        private void btnAcercaDe_Click(object sender, EventArgs e) { lblTituloVista.Text = "Acerca del proyecto"; CargarVista(new UcAcercaDe()); }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea cerrar la aplicación?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }
    }
}
