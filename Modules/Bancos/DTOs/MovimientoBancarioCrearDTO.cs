namespace MiniErp.Backend.Modules.Bancos.DTOs
{
    public class MovimientoBancarioCrearDTO
    {
        public int IdBanco { get; set; }

        public int IdTipoMovimiento { get; set; }

        public string Origen { get; set; } = string.Empty;

        public string NumeroDocumento { get; set; } = string.Empty;

        public decimal Valor { get; set; }
    }
}