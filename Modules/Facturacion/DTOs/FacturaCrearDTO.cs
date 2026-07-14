namespace MiniErp.Backend.Modules.Facturacion.DTOs
{
    public class FacturaCrearDTO
    {
        public int IdCliente { get; set; }

        public int IdBanco { get; set; }

        public string FormaPago { get; set; } = "Transferencia";

        public List<DetalleFacturaCrearDTO> Detalle { get; set; } = new();
    }

    public class DetalleFacturaCrearDTO
    {
        public int IdProducto { get; set; }

        public int Cantidad { get; set; }
    }
}