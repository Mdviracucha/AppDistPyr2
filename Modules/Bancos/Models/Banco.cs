using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniErp.Backend.Modules.Bancos.Models
{
    [Table("Bancos")]
    public class Banco
    {
        [Key]
        public int IdBanco { get; set; }

        public string NombreBanco { get; set; } = string.Empty;

        public string NumeroCuenta { get; set; } = string.Empty;

        public string TipoCuenta { get; set; } = string.Empty;

        public decimal Saldo { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}