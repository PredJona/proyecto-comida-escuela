using System;
using System.Windows.Forms;
using Proy1_Eq__Prob_02_05.Utils;

namespace Proy1_Eq__Prob_02_05.Views
{
    public partial class UcDashboard : UserControl
    {
        public event EventHandler AbrirEstudiantesSolicitado;
        public event EventHandler AbrirRestauranteSolicitado;

        public UcDashboard()
        {
            InitializeComponent();
            TemaApp.PrepararVista(this);
        }

        private void btnAbrirEstudiantes_Click(object sender, EventArgs e)
        {
            EventHandler handler = AbrirEstudiantesSolicitado;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void btnAbrirRestaurante_Click(object sender, EventArgs e)
        {
            EventHandler handler = AbrirRestauranteSolicitado;
            if (handler != null) handler(this, EventArgs.Empty);
        }
    }
}
