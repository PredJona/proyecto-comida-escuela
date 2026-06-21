namespace Proy1_Eq__Prob_02_05.Models
{
    /// <summary>Línea de producto incluida en una factura.</summary>
    public class ItemPedido
    {
        public ItemPedido() { }
        public ItemPedido(ProductoMenu producto, int cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
            Total = producto == null ? 0m : producto.Precio * cantidad;
        }
        public ProductoMenu Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
    }
}
