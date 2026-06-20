using System;
using System.Windows.Forms;
using Proy1_Eq__Prob_02_05.Utils;

namespace Proy1_Eq__Prob_02_05.Views
{
    public partial class UcReportes : UserControl
    {
        public UcReportes()
        {
            InitializeComponent();
            TemaApp.PrepararVista(this);
            TemaApp.EstilizarTabla(dgvReporteEstudiantes);
            TemaApp.EstilizarTabla(dgvFacturas);
            TemaApp.EstilizarTabla(dgvVentasDia);
            AjustarLayout();
            this.Resize += delegate { AjustarLayout(); };
            this.tabReportes.Resize += delegate { AjustarLayout(); };
            this.tabReportes.SelectedIndexChanged += delegate { AjustarLayout(); };
        }

        private void AjustarLayout()
        {
            btnImprimir.Left = System.Math.Max(160, panelCabecera.ClientSize.Width - btnImprimir.Width - 20);
            btnExportar.Left = System.Math.Max(20, btnImprimir.Left - btnExportar.Width - 10);

            int anchoEstudiantes = System.Math.Max(500, tabEstudiantes.ClientSize.Width - 48);
            tablaResumenEstudiantes.SetBounds(24, System.Math.Max(250, tabEstudiantes.ClientSize.Height - 169), anchoEstudiantes, 145);
            dgvReporteEstudiantes.SetBounds(24, 24, anchoEstudiantes, System.Math.Max(190, tablaResumenEstudiantes.Top - 48));

            int anchoRestaurante = System.Math.Max(700, tabRestaurante.ClientSize.Width - 48);
            tablaResumenRestaurante.SetBounds(24, System.Math.Max(250, tabRestaurante.ClientSize.Height - 190), anchoRestaurante, 166);
            int anchoVentas = System.Math.Min(344, System.Math.Max(260, anchoRestaurante / 3));
            int izquierdaVentas = 24 + anchoRestaurante - anchoVentas;
            dgvFacturas.SetBounds(24, 24, System.Math.Max(400, izquierdaVentas - 48), System.Math.Max(190, tablaResumenRestaurante.Top - 48));
            lblVentasDiaTitulo.Left = izquierdaVentas;
            dgvVentasDia.SetBounds(izquierdaVentas, 62, anchoVentas, System.Math.Max(150, tablaResumenRestaurante.Top - 86));
        }

        private void btnExportar_Click(object sender, EventArgs e) { Mensajes.FuncionalidadPendiente(); }
        private void btnImprimir_Click(object sender, EventArgs e) { Mensajes.FuncionalidadPendiente(); }
    }
}
