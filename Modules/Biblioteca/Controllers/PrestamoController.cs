using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Biblioteca.DTOs;
using MiniErp.Backend.Modules.Biblioteca.Services;

namespace MiniErp.Backend.Modules.Biblioteca.Controllers
{
    [ApiController]
    [Route("api/biblioteca/prestamos")]
    public class PrestamoController : ControllerBase
    {
        private readonly PrestamoService _service;

        public PrestamoController(PrestamoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await _service.ListarPrestamosAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] PrestamoCrearDTO dto)
        {
            try
            {
                var prestamo = await _service.CrearPrestamoAsync(dto);
                return Ok(prestamo);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}