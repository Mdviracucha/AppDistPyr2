using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniErp.Backend.Modules.Facturacion.Models
{
    [Table("Facturas")]
    public class Factura
    {
        [Key]
        public int IdFactura { get; set; }

        public string NumeroFactura { get; set; } = string.Empty;

        public int IdCliente { get; set; }

        public DateTime Fecha { get; set; }

        public int IdBanco { get; set; }

        public string FormaPago { get; set; } = string.Empty;

        public decimal Subtotal { get; set; }

        public decimal Iva { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}