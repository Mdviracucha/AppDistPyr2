namespace MiniErp.Backend.Modules.Biblioteca.DTOs
{
    public class LibroDTO
    {
        public int IdLibro { get; set; }

        public string ISBN { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;

        public int IdAutor { get; set; }

        public decimal ValorPrestamo { get; set; }

        public int Stock { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}