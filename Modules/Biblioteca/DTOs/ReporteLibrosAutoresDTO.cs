namespace MiniErp.Backend.Modules.Biblioteca.DTOs
{
    public class ReporteLibrosAutoresDTO
    {
        public string Autor { get; set; } = string.Empty;

        public string Libro { get; set; } = string.Empty;

        public int CantidadPrestada { get; set; }

        public decimal TotalGenerado { get; set; }
    }
}