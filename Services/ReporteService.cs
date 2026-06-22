using System.Collections.Generic;
using System.Linq;
using Proy1_Eq__Prob_02_05.Models;

namespace Proy1_Eq__Prob_02_05.Services
{
    public class ReporteService
    {
        public IEnumerable<FacturaReporte> ObtenerFacturas()
        {
            return RepositorioDatos.Facturas.Select(f => new FacturaReporte
            {
                Dia = f.DiaVenta.ToString(),
                Numero = f.CodigoFactura,
                Cliente = f.Cliente.Nombre,
                Subtotal = f.Subtotal,
                Descuento = f.Descuento + f.Promocion,
                Total = f.TotalPagar
            });
        }

        public IEnumerable<VentaDiaReporte> ObtenerVentasPorDia()
        {
            return RepositorioDatos.Ventas.Select(v => new VentaDiaReporte
            {
                Dia = v.Dia.ToString(),
                Clientes = v.Facturas.Count,
                Total = v.TotalDia
            });
        }

        public decimal ObtenerTotalPeriodo()
        {
            return RepositorioDatos.Ventas.Sum(v => v.TotalDia);
        }

        public int ObtenerClientesAtendidos()
        {
            return RepositorioDatos.Facturas.Count;
        }

        public decimal ObtenerDescuentosAplicados()
        {
            return RepositorioDatos.Facturas.Sum(f => f.Descuento + f.Promocion);
        }
    }
}