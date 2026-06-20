using System.Collections.Generic;
using Proy1_Eq__Prob_02_05.Models;

namespace Proy1_Eq__Prob_02_05.Services
{
    /// <summary>Contrato inicial para los cálculos del Problema 2.</summary>
    public class EstudianteService
    {
        public decimal CalcularPromedio(Estudiante estudiante) { /* TODO: promediar hasta cinco notas. */ return 0m; }
        public decimal CalcularPromedioGeneral(IEnumerable<Estudiante> estudiantes) { /* TODO: promediar los promedios. */ return 0m; }
        public decimal CalcularDesviacion(decimal promedioEstudiante, decimal promedioGeneral) { /* TODO: restar promedio general. */ return 0m; }
        public Estudiante ObtenerPromedioMasAlto(IEnumerable<Estudiante> estudiantes) { /* TODO: localizar el máximo. */ return null; }
        public Estudiante ObtenerPromedioMasBajo(IEnumerable<Estudiante> estudiantes) { /* TODO: localizar el mínimo. */ return null; }
        public bool ValidarNotas(Estudiante estudiante) { /* TODO: validar el intervalo de 0 a 100. */ return false; }
    }
}
