namespace MiniErp.Backend.Modules.Bancos.DTOs
{
    public class ReporteSaldoBancoDTO
    {
        public int IdBanco { get; set; }
        public string Banco { get; set; } = string.Empty;
        public string NumeroCuenta { get; set; } = string.Empty;
        public string TipoCuenta { get; set; } = string.Empty;
        public decimal Saldo { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}