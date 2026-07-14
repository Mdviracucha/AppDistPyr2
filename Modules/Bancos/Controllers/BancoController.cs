using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Bancos.DTOs;
using MiniErp.Backend.Modules.Bancos.Services;

namespace MiniErp.Backend.Modules.Bancos.Controllers
{
    [ApiController]
    [Route("api/bancos")]
    public class BancoController : ControllerBase
    {
        private readonly BancoService _service;

        public BancoController(BancoService service)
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
            var banco = await _service.BuscarPorIdAsync(id);

            if (banco == null)
                return NotFound();

            return Ok(banco);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar([FromBody] BancoDTO dto)
        {
            var banco = await _service.GuardarAsync(dto);
            return Ok(banco);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] BancoDTO dto)
        {
            var actualizado = await _service.ActualizarAsync(id, dto);

            if (!actualizado)
                return NotFound();

            return Ok(new { mensaje = "Banco actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarAsync(id);

            if (!eliminado)
                return NotFound();

            return Ok(new { mensaje = "Banco eliminado correctamente" });
        }
    }
}