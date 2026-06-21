namespace Proy1_Eq__Prob_02_05.Services
{
    /// <summary>Validaciones mínimas seguras; ampliar según los TODO del equipo.</summary>
    public class ValidacionService
    {
        public bool ValidarTextoObligatorio(string valor) { return !string.IsNullOrWhiteSpace(valor); }
        public bool ValidarNota(decimal nota) { return nota >= 0m && nota <= 100m; }
        public bool ValidarEdad(int edad) { return edad >= 0 && edad <= 120; }
        public bool ValidarPago(decimal pago, decimal total) { return pago >= total && total >= 0m; }
        public bool ValidarCantidad(int cantidad) { return cantidad > 0; }
    }
}
