namespace MiniErp.Backend.Modules.Facturacion.DTOs
{
    public class ClienteDTO
    {
        public int IdCliente { get; set; }

        public string CedulaRuc { get; set; } = string.Empty;

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public string Direccion { get; set; } = string.Empty;
    }
}