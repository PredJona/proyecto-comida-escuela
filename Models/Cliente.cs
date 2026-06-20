namespace Proy1_Eq__Prob_02_05.Models
{
    /// <summary>Datos básicos del cliente atendido.</summary>
    public class Cliente
    {
        public Cliente() { }
        public Cliente(string nombre, string genero, int edad) { Nombre = nombre; Genero = genero; Edad = edad; }
        public string Nombre { get; set; }
        public string Genero { get; set; }
        public int Edad { get; set; }
    }
}
