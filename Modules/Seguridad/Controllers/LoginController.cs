using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Seguridad.DTOs;
using MiniErp.Backend.Modules.Seguridad.Services;

namespace MiniErp.Backend.Modules.Seguridad.Controllers
{
    [ApiController]
    [Route("api/login")]
    public class LoginController : ControllerBase
    {
        private readonly LoginService _service;

        public LoginController(LoginService service)
        {
            _service = service;
        }

        // Login Local
        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            return Ok(await _service.Login(dto));
        }

        // Login con Google
        [HttpPost("google")]
        public async Task<IActionResult> LoginGoogle(LoginGoogleDTO dto)
        {
            try
            {
                return Ok(await _service.LoginGoogle(dto));
            }
            catch
            {
                return BadRequest(new
                {
                    acceso = false,
                    mensaje = "Token de Google inválido."
                });
            }
        }
    }
}