using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Bancos.DTOs;
using MiniErp.Backend.Modules.Bancos.Services;

namespace MiniErp.Backend.Modules.Bancos.Controllers
{
    [ApiController]
    [Route("api/bancos/tipos-movimiento")]
    public class TipoMovimientoController : ControllerBase
    {
        private readonly TipoMovimientoService _service;

        public TipoMovimientoController(TipoMovimientoService service)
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
            var tipo = await _service.BuscarPorIdAsync(id);

            if (tipo == null)
                return NotFound();

            return Ok(tipo);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar([FromBody] TipoMovimientoDTO dto)
        {
            var tipo = await _service.GuardarAsync(dto);
            return Ok(tipo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] TipoMovimientoDTO dto)
        {
            var actualizado = await _service.ActualizarAsync(id, dto);

            if (!actualizado)
                return NotFound();

            return Ok(new { mensaje = "Tipo de movimiento actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarAsync(id);

            if (!eliminado)
                return NotFound();

            return Ok(new { mensaje = "Tipo de movimiento eliminado correctamente" });
        }
    }
}