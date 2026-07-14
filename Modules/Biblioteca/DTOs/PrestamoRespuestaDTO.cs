namespace MiniErp.Backend.Modules.Biblioteca.DTOs
{
    public class PrestamoRespuestaDTO
    {
        public int IdPrestamo { get; set; }

        public string NumeroPrestamo { get; set; } = string.Empty;

        public DateTime FechaPrestamo { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public int IdBanco { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Iva { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; } = string.Empty;

        public List<DetallePrestamoRespuestaDTO> Detalle { get; set; } = new();
    }

    public class DetallePrestamoRespuestaDTO
    {
        public string Libro { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public DateTime FechaEntrega { get; set; }

        public decimal ValorUnitario { get; set; }

        public decimal Subtotal { get; set; }
    }
}