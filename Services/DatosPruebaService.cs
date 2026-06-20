using System.Collections.Generic;
using Proy1_Eq__Prob_02_05.Models;

namespace Proy1_Eq__Prob_02_05.Services
{
    public class DatosPruebaService
    {
        public IList<Estudiante> CargarEstudiantes() { /* TODO: cargar mínimo 10 estudiantes representativos. */ return new List<Estudiante>(); }
        public IList<ProductoMenu> CargarMenuRestaurante() { /* TODO: centralizar el menú suministrado. */ return new List<ProductoMenu>(); }
        public IList<VentaDia> CargarVentas() { /* TODO: cargar 3 días y 5 clientes por día. */ return new List<VentaDia>(); }
    }
}
