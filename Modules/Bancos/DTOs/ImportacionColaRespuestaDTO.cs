namespace MiniErp.Backend.Modules.Bancos.DTOs
{
    public class ImportacionColaRespuestaDTO
    {
        public int MensajesImportados { get; set; }

        public int MensajesConError { get; set; }

        public string Mensaje { get; set; } = string.Empty;
    }
}