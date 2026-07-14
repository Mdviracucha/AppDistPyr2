using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniErp.Backend.Modules.Bancos.Models
{
    [Table("MovimientosBancarios")]
    public class MovimientoBancario
    {
        [Key]
        public int IdMovimiento { get; set; }

        public int IdBanco { get; set; }

        public int IdTipoMovimiento { get; set; }

        public string Origen { get; set; } = string.Empty;

        public string NumeroDocumento { get; set; } = string.Empty;

        public decimal Valor { get; set; }

        public DateTime Fecha { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}