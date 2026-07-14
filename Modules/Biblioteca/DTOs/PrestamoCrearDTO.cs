namespace MiniErp.Backend.Modules.Biblioteca.DTOs
{
    public class PrestamoCrearDTO
    {
        public string Descripcion { get; set; } = string.Empty;

        public int IdBanco { get; set; }

        public List<DetallePrestamoCrearDTO> Detalle { get; set; } = new();
    }

    public class DetallePrestamoCrearDTO
    {
        public int IdLibro { get; set; }

        public int Cantidad { get; set; }

        public DateTime FechaEntrega { get; set; }
    }
}