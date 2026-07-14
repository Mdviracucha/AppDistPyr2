namespace MiniErp.Backend.Shared.Messaging
{
    public class PagoBancoMessage
    {
        public string Origen { get; set; } = string.Empty;

        public string NumeroDocumento { get; set; } = string.Empty;

        public int IdBanco { get; set; }

        public decimal Valor { get; set; }

        public string FormaPago { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }
    }
}