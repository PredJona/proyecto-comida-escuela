using System.Collections.Generic;
using Proy1_Eq__Prob_02_05.Models;

namespace Proy1_Eq__Prob_02_05.Services
{
    public class ReporteService
    {
        public string GenerarResumenEstudiantes(IEnumerable<Estudiante> estudiantes) { /* TODO */ return string.Empty; }
        public string GenerarResumenRestaurante(IEnumerable<VentaDia> ventas) { /* TODO */ return string.Empty; }
        public IDictionary<string, decimal> ObtenerVentasPorDia(IEnumerable<VentaDia> ventas) { /* TODO */ return new Dictionary<string, decimal>(); }
        public decimal ObtenerTotalGeneral(IEnumerable<VentaDia> ventas) { /* TODO */ return 0m; }
    }
}
