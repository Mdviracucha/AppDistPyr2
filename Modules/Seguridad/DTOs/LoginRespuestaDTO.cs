namespace MiniErp.Backend.Modules.Seguridad.DTOs
{
    public class LoginRespuestaDTO
    {
        public bool Acceso { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public string Mensaje { get; set; } = string.Empty;
    }
}