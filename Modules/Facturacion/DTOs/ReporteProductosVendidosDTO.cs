namespace MiniErp.Backend.Modules.Facturacion.DTOs
{
    public class ReporteProductosVendidosDTO
    {
        public int IdProducto { get; set; }

        public string Producto { get; set; } = string.Empty;

        public int CantidadVendida { get; set; }

        public decimal TotalVendido { get; set; }
    }
}