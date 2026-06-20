namespace Proy1_Eq__Prob_02_05.Models
{
    /// <summary>Representa un estudiante y sus resultados académicos.</summary>
    public class Estudiante
    {
        public Estudiante() { }

        public Estudiante(string nombre, string apellido, decimal nota1, decimal nota2, decimal nota3, decimal nota4, decimal nota5)
        {
            Nombre = nombre;
            Apellido = apellido;
            Nota1 = nota1;
            Nota2 = nota2;
            Nota3 = nota3;
            Nota4 = nota4;
            Nota5 = nota5;
        }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public decimal Nota1 { get; set; }
        public decimal Nota2 { get; set; }
        public decimal Nota3 { get; set; }
        public decimal Nota4 { get; set; }
        public decimal Nota5 { get; set; }
        public decimal Promedio { get; set; }
        public decimal Desviacion { get; set; }
        public string Estado { get; set; }
        public string NombreCompleto { get { return (Nombre + " " + Apellido).Trim(); } }
    }
}
