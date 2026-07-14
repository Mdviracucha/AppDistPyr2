using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniErp.Backend.Modules.Facturacion.Models
{
    [Table("Productos")]
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }

        public string Codigo { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public decimal PrecioUnitario { get; set; }

        public int Stock { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}