namespace MiniErp.Backend.Modules.Bancos.DTOs
{
    public class TipoMovimientoDTO
    {
        public int IdTipoMovimiento { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;
    }
}