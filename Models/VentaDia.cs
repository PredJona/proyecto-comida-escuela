using System;
using System.Collections.Generic;

namespace Proy1_Eq__Prob_02_05.Models
{
    /// <summary>Agrupa las facturas registradas para un día.</summary>
    public class VentaDia
    {
        public VentaDia() { Facturas = new List<Factura>(); }
        public DayOfWeek Dia { get; set; }
        public List<Factura> Facturas { get; set; }
        public decimal TotalDia { get; set; }
    }
}
