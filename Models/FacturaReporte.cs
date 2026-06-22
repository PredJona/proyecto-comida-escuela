namespace Proy1_Eq__Prob_02_05.Models
{
    public class FacturaReporte
    {
        public string Dia { get; set; }
        public string Numero { get; set; }
        public string Cliente { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
    }
}