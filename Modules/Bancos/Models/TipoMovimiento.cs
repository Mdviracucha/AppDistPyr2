using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniErp.Backend.Modules.Bancos.Models
{
    [Table("TiposMovimiento")]
    public class TipoMovimiento
    {
        [Key]
        public int IdTipoMovimiento { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;
    }
}