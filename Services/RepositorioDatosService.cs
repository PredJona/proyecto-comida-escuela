using Proy1_Eq__Prob_02_05.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proy1_Eq__Prob_02_05.Services
{
    /// <summary>
    /// Almacén central en memoria, compartido por todas las pantallas mientras el programa está abierto.
    /// Cada funcionalidad agrega su propia lista.
    /// </summary>
    public static class RepositorioDatos
    {
        public static List<Estudiante> Estudiantes { get; } = new List<Estudiante>();
        public static List<Factura> Facturas { get; } = new List<Factura>();
        public static List<VentaDia> Ventas { get; } = new List<VentaDia>();
    }
}