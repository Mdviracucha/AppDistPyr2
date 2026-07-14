namespace MiniErp.Backend.Modules.Bancos.DTOs
{
    public class MovimientoBancarioRespuestaDTO
    {
        public int IdMovimiento { get; set; }

        public string Banco { get; set; } = string.Empty;

        public string TipoMovimiento { get; set; } = string.Empty;

        public string Origen { get; set; } = string.Empty;

        public string NumeroDocumento { get; set; } = string.Empty;

        public decimal Valor { get; set; }

        public DateTime Fecha { get; set; }

        public string Estado { get; set; } = string.Empty;
    }
}