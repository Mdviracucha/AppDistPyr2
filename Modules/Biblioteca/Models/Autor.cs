using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniErp.Backend.Modules.Biblioteca.Models
{
    [Table("Autores")]
    public class Autor
    {
        [Key]
        public int IdAutor { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;
    }
}