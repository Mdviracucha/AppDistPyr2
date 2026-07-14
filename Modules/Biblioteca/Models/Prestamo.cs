using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniErp.Backend.Modules.Biblioteca.Models
{
    [Table("Prestamos")]
    public class Prestamo
    {
        [Key]
        public int IdPrestamo { get; set; }

        public string NumeroPrestamo { get; set; } = string.Empty;

        public DateTime FechaPrestamo { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public int IdBanco { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Iva { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}