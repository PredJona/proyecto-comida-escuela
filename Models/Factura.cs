using System;
using System.Collections.Generic;

namespace Proy1_Eq__Prob_02_05.Models
{
    /// <summary>Factura emitida a un cliente del restaurante.</summary>
    public class Factura
    {
        public Factura() { Items = new List<ItemPedido>(); }
        public string CodigoFactura { get; set; }
        public Cliente Cliente { get; set; }
        public DayOfWeek DiaVenta { get; set; }
        public List<ItemPedido> Items { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Promocion { get; set; }
        public decimal Descuento { get; set; }
        public decimal ItbmsAsumido { get; set; }
        public decimal TotalPagar { get; set; }
        public decimal PagoRecibido { get; set; }
        public decimal Cambio { get; set; }
    }
}
