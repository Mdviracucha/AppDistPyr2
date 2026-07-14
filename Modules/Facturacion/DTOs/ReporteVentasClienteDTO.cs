namespace MiniErp.Backend.Modules.Facturacion.DTOs
{
    public class ReporteVentasClienteDTO
    {
        public int IdFactura { get; set; }

        public string NumeroFactura { get; set; } = string.Empty;

        public string Cliente { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Iva { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}