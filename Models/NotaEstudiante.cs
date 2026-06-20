namespace Proy1_Eq__Prob_02_05.Models
{
    /// <summary>Describe una nota individual dentro de una evaluación.</summary>
    public class NotaEstudiante
    {
        public NotaEstudiante() { }
        public NotaEstudiante(int numeroExamen, decimal valor) { NumeroExamen = numeroExamen; Valor = valor; }
        public int NumeroExamen { get; set; }
        public decimal Valor { get; set; }
    }
}
