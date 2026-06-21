namespace Proy1_Eq__Prob_02_05.Models
{
    /// <summary>Elemento disponible en el menú del restaurante.</summary>
    public class ProductoMenu
    {
        public ProductoMenu() { }
        public ProductoMenu(int codigo, string nombre, decimal precio) { Codigo = codigo; Nombre = nombre; Precio = precio; }
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public override string ToString() { return Nombre; }
    }
}
