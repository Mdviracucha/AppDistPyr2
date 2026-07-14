namespace MiniErp.Backend.Modules.Biblioteca.DTOs
{
    public class ReporteLibrosEntregaDTO
    {
        public string NumeroPrestamo { get; set; } = string.Empty;

        public string Libro { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public DateTime FechaEntrega { get; set; }

        public decimal ValorUnitario { get; set; }

        public decimal Subtotal { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}