using System;
using System.Windows.Forms;
using Proy1_Eq__Prob_02_05.Models;
using Proy1_Eq__Prob_02_05.Services;
using Proy1_Eq__Prob_02_05.Utils;

namespace Proy1_Eq__Prob_02_05.Views
{
    public partial class UcReportes : UserControl
    {
        private readonly EstudianteService estudianteService = new EstudianteService();
        private readonly ReporteService reporteService = new ReporteService();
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
            this.tabReportes.SelectedIndexChanged += delegate 
{
    AjustarLayout();
    CargarReporteEstudiantes();
    CargarReporteRestaurante();
};
        }

        private void CargarReporteEstudiantes()
        {
            dgvReporteEstudiantes.Rows.Clear();

            var estudiantes = RepositorioDatos.Estudiantes;
            if (estudiantes.Count == 0)
            {
                lblPromedioGeneral.Text = "0.00";
                lblPromedioAlto.Text = "0.00";
                lblPromedioBajo.Text = "0.00";
                return;
            }

            decimal promedioGeneral = estudianteService.CalcularPromedioGeneral(estudiantes);
            Estudiante estudianteAlto = estudianteService.ObtenerPromedioMasAlto(estudiantes);
            Estudiante estudianteBajo = estudianteService.ObtenerPromedioMasBajo(estudiantes);

            foreach (var estudiante in estudiantes)
            {
                dgvReporteEstudiantes.Rows.Add(
                    estudiante.Nombre,
                    estudiante.Apellido,
                    estudiante.Promedio.ToString("0.00"),
                    estudiante.Desviacion.ToString("+0.00;-0.00;0.00"),
                    estudiante.Estado);
            }

            lblPromedioGeneral.Text = promedioGeneral.ToString("0.00");
            lblPromedioAlto.Text = estudianteAlto.Promedio.ToString("0.00");
            lblPromedioBajo.Text = estudianteBajo.Promedio.ToString("0.00");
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
        private void CargarReporteRestaurante()
{
    dgvFacturas.Rows.Clear();
    dgvVentasDia.Rows.Clear();

    // Facturas
    foreach (var f in reporteService.ObtenerFacturas())
    {
        dgvFacturas.Rows.Add(
            f.Dia,
            f.Numero,
            f.Cliente,
            f.Subtotal.ToString("0.00"),
            f.Descuento.ToString("0.00"),
            f.Total.ToString("0.00")
        );
    }

    // Ventas por día
    foreach (var v in reporteService.ObtenerVentasPorDia())
    {
        dgvVentasDia.Rows.Add(
            v.Dia,
            v.Clientes,
            v.Total.ToString("0.00")
        );
    }

    // Cards del resumen
    lblTotalPeriodo.Text = "$" + reporteService.ObtenerTotalPeriodo().ToString("0.00");
    lblClientesAtendidos.Text = reporteService.ObtenerClientesAtendidos().ToString();
    lblDescuentosAplicados.Text = "$" + reporteService.ObtenerDescuentosAplicados().ToString("0.00");
}
    }
}