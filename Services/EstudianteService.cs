using System;
using System.Collections.Generic;
using System.Linq;
using Proy1_Eq__Prob_02_05.Models;

namespace Proy1_Eq__Prob_02_05.Services
{
    /// <summary>Contrato inicial para los cálculos del Problema 2.</summary>
    public class EstudianteService
    {
        public decimal CalcularPromedio(Estudiante estudiante)
        {
            decimal suma = estudiante.Nota1 + estudiante.Nota2 + estudiante.Nota3 + estudiante.Nota4 + estudiante.Nota5;
            return suma / 5;
        }

        public decimal CalcularPromedioGeneral(IEnumerable<Estudiante> estudiantes)
        {
            var lista = estudiantes.ToList();
            if (lista.Count == 0) return 0m;

            decimal sumaPromedios = lista.Sum(e => e.Promedio);
            return sumaPromedios / lista.Count;
        }

        public decimal CalcularDesviacion(decimal promedioEstudiante, decimal promedioGeneral)
        {
            return promedioEstudiante - promedioGeneral;
        }

        public Estudiante ObtenerPromedioMasAlto(IEnumerable<Estudiante> estudiantes)
        {
            var lista = estudiantes.ToList();
            if (lista.Count == 0) return null;

            Estudiante masAlto = lista[0];
            foreach (var estudiante in lista)
            {
                if (estudiante.Promedio > masAlto.Promedio)
                    masAlto = estudiante;
            }
            return masAlto;
        }

        public Estudiante ObtenerPromedioMasBajo(IEnumerable<Estudiante> estudiantes)
        {
            var lista = estudiantes.ToList();
            if (lista.Count == 0) return null;

            Estudiante masBajo = lista[0];
            foreach (var estudiante in lista)
            {
                if (estudiante.Promedio < masBajo.Promedio)
                    masBajo = estudiante;
            }
            return masBajo;
        }

        public bool ValidarNotas(Estudiante estudiante)
        {
            decimal[] notas = { estudiante.Nota1, estudiante.Nota2, estudiante.Nota3, estudiante.Nota4, estudiante.Nota5 };
            foreach (decimal nota in notas)
            {
                if (nota < 0 || nota > 100) return false;
            }
            return true;
        }
    }
}