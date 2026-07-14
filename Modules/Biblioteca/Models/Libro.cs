using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniErp.Backend.Modules.Biblioteca.Models
{
    [Table("Libros")]
    public class Libro
    {
        [Key]
        public int IdLibro { get; set; }

        public string ISBN { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;

        public int IdAutor { get; set; }

        public decimal ValorPrestamo { get; set; }

        public int Stock { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}