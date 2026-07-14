namespace MiniErp.Backend.Modules.Seguridad.DTOs
{
    public class LoginDTO
    {
        public string Correo { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}