using System;
using System.Collections.Generic;
using System.Linq;
using Proy1_Eq__Prob_02_05.Models;

namespace Proy1_Eq__Prob_02_05.Services
{
    /// <summary>Contrato inicial para los cálculos del Problema 5.</summary>
    public class RestauranteService
    {
        public decimal CalcularSubtotal(IEnumerable<ItemPedido> items)
        {
            var lista = items.ToList();
            decimal subtotal = 0m;
            foreach (var item in lista)
            {
                subtotal += item.Total;
            }
            return subtotal;
        }

        public decimal CalcularPromocion(decimal subtotal, DayOfWeek dia)
        {
            if (dia >= DayOfWeek.Monday && dia <= DayOfWeek.Friday)
            {
                return subtotal * 0.50m;
            }
            return 0m;
        }

        public decimal CalcularDescuentoPensionado(decimal subtotal, Cliente cliente, DayOfWeek dia)
        {
            if (dia == DayOfWeek.Saturday || dia == DayOfWeek.Sunday)
            {
                if (EsPensionadoOJubilado(cliente))
                {
                    return subtotal * 0.15m;
                }
            }
            return 0m;
        }

        public decimal CalcularTotalPagar(decimal subtotal, decimal promocion, decimal descuento)
        {
            decimal neto = subtotal - promocion - descuento;
            decimal itbms = neto * 0.07m;
            return neto + itbms;
        }

        public decimal CalcularCambio(decimal totalPagar, decimal pagoRecibido)
        {
            return pagoRecibido - totalPagar;
        }

        public bool EsPensionadoOJubilado(Cliente cliente)
        {
            if (cliente.Genero == "Mujer")
            {
                return cliente.Edad > 56;
            }
            if (cliente.Genero == "Hombre")
            {
                return cliente.Edad > 60;
            }
            return false;
        }
    }
}
