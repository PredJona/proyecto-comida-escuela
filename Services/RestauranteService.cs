using System;
using System.Collections.Generic;
using Proy1_Eq__Prob_02_05.Models;

namespace Proy1_Eq__Prob_02_05.Services
{
    /// <summary>Contrato inicial para los cálculos del Problema 5.</summary>
    public class RestauranteService
    {
        public decimal CalcularSubtotal(IEnumerable<ItemPedido> items) { /* TODO: sumar líneas del pedido. */ return 0m; }
        public decimal CalcularPromocion(decimal subtotal, DayOfWeek dia) { /* TODO: aplicar 50% de lunes a viernes. */ return 0m; }
        public decimal CalcularDescuentoPensionado(decimal subtotal, Cliente cliente, DayOfWeek dia) { /* TODO: aplicar 15% en fin de semana. */ return 0m; }
        public decimal CalcularTotalPagar(decimal subtotal, decimal promocion, decimal descuento) { /* TODO: calcular total; el restaurante asume ITBMS. */ return 0m; }
        public decimal CalcularCambio(decimal totalPagar, decimal pagoRecibido) { /* TODO: validar pago y calcular cambio. */ return 0m; }
        public bool EsPensionadoOJubilado(Cliente cliente) { /* TODO: mujer > 56, hombre > 60. */ return false; }
    }
}
