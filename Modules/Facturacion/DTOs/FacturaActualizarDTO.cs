namespace MiniErp.Backend.Modules.Facturacion.DTOs
{
    public class FacturaActualizarDTO
    {
        public int IdCliente { get; set; }

        public int IdBanco { get; set; }

        public string FormaPago { get; set; } = string.Empty;

        public List<FacturaActualizarDetalleDTO> Detalle { get; set; } = new();
    }
}