using System;
using System.Windows.Forms;
using Proy1_Eq__Prob_02_05.Services;
using Proy1_Eq__Prob_02_05.Utils;
using Proy1_Eq__Prob_02_05.Models;
using System.Collections.Generic;
using System.Linq;

namespace Proy1_Eq__Prob_02_05.Views
{
    public partial class UcRestaurante : UserControl
    {
        private readonly ValidacionService validacionService = new ValidacionService();
        private readonly RestauranteService restauranteService = new RestauranteService();

        public UcRestaurante()
        {
            InitializeComponent();
            TemaApp.PrepararVista(this);
            TemaApp.EstilizarTabla(dgvMenu);
            TemaApp.EstilizarTabla(dgvPedido);
            CargarMenu();
            cboDiaVenta.SelectedIndex = 0;
            cboGenero.SelectedIndex = 0;
            cboMetodoPago.SelectedIndex = 0;
            AjustarLayoutCentral();
            panelCentro.Resize += delegate { AjustarLayoutCentral(); };
        }

        private void AjustarLayoutCentral()
        {
            int ancho = System.Math.Max(320, panelCentro.ClientSize.Width - 36);
            int alto = System.Math.Max(600, panelCentro.ClientSize.Height);
            int altoMenu = System.Math.Max(190, (alto - 160) / 2);
            dgvMenu.SetBounds(18, 44, ancho, altoMenu);
            btnAgregarProducto.SetBounds(System.Math.Max(18, panelCentro.ClientSize.Width - 198), dgvMenu.Bottom + 8, 180, 38);
            lblPedidoTitulo.Top = btnAgregarProducto.Bottom + 12;
            dgvPedido.SetBounds(18, lblPedidoTitulo.Bottom + 8, ancho, System.Math.Max(150, alto - lblPedidoTitulo.Bottom - 64));
            btnQuitarProducto.SetBounds(System.Math.Max(18, panelCentro.ClientSize.Width - 198), alto - 46, 180, 38);
            btnQuitarProducto.BringToFront();
        }
private List<ItemPedido> ObtenerItemsPedido()
{
    var items = new List<ItemPedido>();

    foreach (DataGridViewRow fila in dgvPedido.Rows)
    {
        string nombre = fila.Cells[0].Value.ToString();
        decimal precio = decimal.Parse(fila.Cells[1].Value.ToString().Replace("$", ""));
        int cantidad = int.Parse(fila.Cells[2].Value.ToString());

        var producto = new ProductoMenu(0, nombre, precio);
        items.Add(new ItemPedido(producto, cantidad));
    }

    return items;
}
        private void CargarMenu()
        {
            object[,] productos = {
                { 1, "Judías verdes con tomate, jamón y pechuga de pollo a la plancha", 15.75m },
                { 2, "Berenjenas agridulces con hamburguesa de ternera a la plancha", 20.95m },
                { 3, "Pimientos rellenos de carne y queso con ensalada", 12.98m },
                { 4, "Arroz con pollo", 6.87m },
                { 5, "Croquetas de arroz rellenas con jamón york", 7.23m },
                { 6, "Pollo al ajillo con salsa de tomate", 9.75m },
                { 7, "Ensalada de vegetales frescos", 3.65m },
                { 8, "Cheesecake", 4.98m },
                { 9, "Pastel de manzana enrollado", 5.99m },
                { 10, "Limonada o granizado de frutas", 4.95m },
                { 11, "Helado", 2.75m },
                { 12, "Malteada", 2.25m },
                { 13, "Frappe", 5.37m }
            };
            for (int i = 0; i < productos.GetLength(0); i++)
                dgvMenu.Rows.Add(productos[i, 0], productos[i, 1], productos[i, 2], 1);
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null) { Mensajes.Error("Seleccione un producto del menú."); return; }
            int cantidad;
            if (!int.TryParse(Convert.ToString(dgvMenu.CurrentRow.Cells[3].Value), out cantidad) || !validacionService.ValidarCantidad(cantidad))
            {
                Mensajes.Error("La cantidad debe ser un entero mayor que cero.");
                return;
            }
            decimal precio = Convert.ToDecimal(dgvMenu.CurrentRow.Cells[2].Value);
            dgvPedido.Rows.Add(dgvMenu.CurrentRow.Cells[1].Value, precio.ToString("C2"), cantidad, (precio * cantidad).ToString("C2"));
        }

        private void btnQuitarProducto_Click(object sender, EventArgs e)
        {
            if (dgvPedido.CurrentRow == null) { Mensajes.Error("Seleccione un producto del pedido."); return; }
            dgvPedido.Rows.Remove(dgvPedido.CurrentRow);
        }

        private void btnGenerarFactura_Click(object sender, EventArgs e)
        {
             if (!validacionService.ValidarTextoObligatorio(txtRestaurante.Text) ||
        !validacionService.ValidarTextoObligatorio(txtNumeroFactura.Text) ||
        !validacionService.ValidarTextoObligatorio(txtCliente.Text))
    {
        Mensajes.Error("Complete el restaurante, número de factura y nombre del cliente.");
        return;
    }

    if (dgvPedido.Rows.Count == 0)
    {
        Mensajes.Error("Agregue al menos un producto al pedido.");
        return;
    }

    // Crear cliente
    var cliente = new Cliente(
        txtCliente.Text.Trim(),
        cboGenero.SelectedItem.ToString(),
        (int)nudEdad.Value
    );

    // Crear factura
    var factura = new Factura
    {
        CodigoFactura = txtNumeroFactura.Text.Trim(),
        Cliente = cliente,
        DiaVenta = (DayOfWeek)cboDiaVenta.SelectedIndex,
        Items = ObtenerItemsPedido()
    };

    // Cálculos
    factura.Subtotal = restauranteService.CalcularSubtotal(factura.Items);
    factura.Promocion = restauranteService.CalcularPromocion(factura.Subtotal, factura.DiaVenta);
    factura.Descuento = restauranteService.CalcularDescuentoPensionado(factura.Subtotal, cliente, factura.DiaVenta);
    factura.TotalPagar = restauranteService.CalcularTotalPagar(factura.Subtotal, factura.Promocion, factura.Descuento);

    factura.PagoRecibido = nudPagoRecibido.Value;
    factura.Cambio = restauranteService.CalcularCambio(factura.TotalPagar, factura.PagoRecibido);

    // Mostrar en pantalla
    lblSubtotalValor.Text = factura.Subtotal.ToString("C2");
    lblPromocionValor.Text = factura.Promocion.ToString("C2");
    lblDescuentoValor.Text = factura.Descuento.ToString("C2");
    lblItbmsValor.Text = (factura.TotalPagar - (factura.Subtotal - factura.Promocion - factura.Descuento)).ToString("C2");
    lblTotalValor.Text = factura.TotalPagar.ToString("C2");
    lblPagoValor.Text = factura.PagoRecibido.ToString("C2");
    lblCambioValor.Text = factura.Cambio.ToString("C2");

    // Guardar factura en memoria
    RepositorioDatos.Facturas.Add(factura);

    Mensajes.Informacion("Factura generada correctamente.");
        }

        private void btnRegistrarVenta_Click(object sender, EventArgs e) {
    if (RepositorioDatos.Facturas.Count == 0)
    {
        Mensajes.Error("No hay facturas generadas para registrar.");
        return;
    }

    var dia = (DayOfWeek)cboDiaVenta.SelectedIndex;

    // Buscar si ya existe venta del día
    var ventaDia = RepositorioDatos.Ventas.Find(v => v.Dia == dia);

    if (ventaDia == null)
    {
        ventaDia = new VentaDia { Dia = dia };
        RepositorioDatos.Ventas.Add(ventaDia);
    }

    // Agregar facturas del día
    foreach (var factura in RepositorioDatos.Facturas)
    {
        if (factura.DiaVenta == dia && !ventaDia.Facturas.Contains(factura))
            ventaDia.Facturas.Add(factura);
    }

    // Recalcular total del día
    ventaDia.TotalDia = ventaDia.Facturas.Sum(f => f.TotalPagar);

    Mensajes.Informacion("Venta registrada correctamente.");
}
        private void btnVerResumen_Click(object sender, EventArgs e)
{
    Mensajes.Informacion("Abra el módulo de reportes para ver el resumen completo.");
}

        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            txtCliente.Clear();
            nudEdad.Value = 0;
            nudPagoRecibido.Value = 0;
            dgvPedido.Rows.Clear();
            lblSubtotalValor.Text = "$0.00";
            lblPromocionValor.Text = "$0.00";
            lblDescuentoValor.Text = "$0.00";
            lblItbmsValor.Text = "$0.00";
            lblTotalValor.Text = "$0.00";
            lblPagoValor.Text = "$0.00";
            lblCambioValor.Text = "$0.00";
            txtCliente.Focus();
        }
        
        
    }
}
