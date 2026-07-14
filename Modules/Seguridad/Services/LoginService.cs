using Google.Apis.Auth;
using MiniErp.Backend.Modules.Seguridad.DTOs;
using MiniErp.Backend.Modules.Seguridad.Models;
using MiniErp.Backend.Modules.Seguridad.Repositories;

namespace MiniErp.Backend.Modules.Seguridad.Services
{
    public class LoginService
    {
        private readonly UsuarioRepository _repository;
        private readonly IConfiguration _configuration;

        public LoginService(UsuarioRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public async Task<LoginRespuestaDTO> Login(LoginDTO dto)
        {
            var usuario = await _repository.BuscarPorCorreoAsync(dto.Correo);

            if (usuario == null)
                return new LoginRespuestaDTO { Acceso = false, Mensaje = "Usuario no existe." };

            if (usuario.Password != dto.Password)
                return new LoginRespuestaDTO { Acceso = false, Mensaje = "Contraseña incorrecta." };

            return new LoginRespuestaDTO
            {
                Acceso = true,
                Nombre = usuario.Nombre,
                Rol = usuario.Rol,
                Mensaje = "Acceso correcto."
            };
        }

        public async Task<LoginRespuestaDTO> LoginGoogle(LoginGoogleDTO dto)
        {
            var clientId = _configuration["GoogleAuth:ClientId"];

            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { clientId }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(dto.Token, settings);

            var usuario = await _repository.BuscarPorCorreoAsync(payload.Email);

            if (usuario == null)
            {
                usuario = new Usuario
                {
                    Nombre = payload.Name,
                    Correo = payload.Email,
                    Password = "GOOGLE",
                    Rol = "Usuario"
                };

                await _repository.GuardarAsync(usuario);
            }

            return new LoginRespuestaDTO
            {
                Acceso = true,
                Nombre = usuario.Nombre,
                Rol = usuario.Rol,
                Mensaje = "Acceso con Google correcto."
            };
        }
    }
}