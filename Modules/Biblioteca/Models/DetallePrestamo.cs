using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniErp.Backend.Modules.Biblioteca.Models
{
    [Table("DetallePrestamo")]
    public class DetallePrestamo
    {
        [Key]
        public int IdDetallePrestamo { get; set; }

        public int IdPrestamo { get; set; }

        public int IdLibro { get; set; }

        public int Cantidad { get; set; }

        public DateTime FechaEntrega { get; set; }

        public decimal ValorUnitario { get; set; }

        public decimal Subtotal { get; set; }
    }
}