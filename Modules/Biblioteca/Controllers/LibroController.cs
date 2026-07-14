using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Biblioteca.DTOs;
using MiniErp.Backend.Modules.Biblioteca.Services;

namespace MiniErp.Backend.Modules.Biblioteca.Controllers
{
    [ApiController]
    [Route("api/biblioteca/libros")]
    public class LibroController : ControllerBase
    {
        private readonly LibroService _service;

        public LibroController(LibroService service)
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
            var libro = await _service.BuscarPorIdAsync(id);

            if (libro == null)
                return NotFound();

            return Ok(libro);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar([FromBody] LibroDTO dto)
        {
            try
            {
                var libro = await _service.GuardarAsync(dto);
                return Ok(libro);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] LibroDTO dto)
        {
            try
            {
                var actualizado = await _service.ActualizarAsync(id, dto);

                if (!actualizado)
                    return NotFound();

                return Ok(new { mensaje = "Libro actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarAsync(id);

            if (!eliminado)
                return NotFound();

            return Ok(new { mensaje = "Libro eliminado correctamente" });
        }
    }
}