using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Biblioteca.DTOs;
using MiniErp.Backend.Modules.Biblioteca.Services;

namespace MiniErp.Backend.Modules.Biblioteca.Controllers
{
    [ApiController]
    [Route("api/biblioteca/autores")]
    public class AutorController : ControllerBase
    {
        private readonly AutorService _service;

        public AutorController(AutorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await _service.ListarAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var autor = await _service.BuscarPorIdAsync(id);

            if (autor == null)
                return NotFound();

            return Ok(autor);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar([FromBody] AutorDTO dto)
        {
            var autor = await _service.GuardarAsync(dto);
            return Ok(autor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] AutorDTO dto)
        {
            var actualizado = await _service.ActualizarAsync(id, dto);

            if (!actualizado)
                return NotFound();

            return Ok(new { mensaje = "Autor actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarAsync(id);

            if (!eliminado)
                return NotFound();

            return Ok(new { mensaje = "Autor eliminado correctamente" });
        }
    }
}