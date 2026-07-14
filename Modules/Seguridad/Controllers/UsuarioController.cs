using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Seguridad.DTOs;
using MiniErp.Backend.Modules.Seguridad.Services;

namespace MiniErp.Backend.Modules.Seguridad.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioService _service;

        public UsuarioController(UsuarioService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await _service.ListarAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var usuario = await _service.BuscarAsync(id);

            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(UsuarioDTO dto)
        {
            try
            {
                return Ok(await _service.GuardarAsync(dto));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, UsuarioDTO dto)
        {
            var ok = await _service.ActualizarAsync(id, dto);

            if (!ok)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var ok = await _service.EliminarAsync(id);

            if (!ok)
                return NotFound();

            return Ok();
        }
    }
}