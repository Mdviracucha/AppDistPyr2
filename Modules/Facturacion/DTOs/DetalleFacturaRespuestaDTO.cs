namespace MiniErp.Backend.Modules.Facturacion.DTOs
{
    public class DetalleFacturaRespuestaDTO
    {
        public int IdProducto { get; set; }

        public string Producto { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal { get; set; }
    }
}