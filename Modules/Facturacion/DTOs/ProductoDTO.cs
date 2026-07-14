namespace MiniErp.Backend.Modules.Facturacion.DTOs
{
    public class ProductoDTO
    {
        public int IdProducto { get; set; }

        public string Codigo { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public decimal PrecioUnitario { get; set; }

        public int Stock { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}