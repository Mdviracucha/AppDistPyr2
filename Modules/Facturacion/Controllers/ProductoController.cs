using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Facturacion.DTOs;
using MiniErp.Backend.Modules.Facturacion.Services;

namespace MiniErp.Backend.Modules.Facturacion.Controllers
{
    [ApiController]
    [Route("api/facturacion/productos")]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoService _service;

        public ProductoController(ProductoService service)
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
            var producto = await _service.BuscarPorIdAsync(id);

            if (producto == null)
                return NotFound();

            return Ok(producto);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar([FromBody] ProductoDTO dto)
        {
            var producto = await _service.GuardarAsync(dto);
            return Ok(producto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ProductoDTO dto)
        {
            var actualizado = await _service.ActualizarAsync(id, dto);

            if (!actualizado)
                return NotFound();

            return Ok(new { mensaje = "Producto actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _service.EliminarAsync(id);

            if (!eliminado)
                return NotFound();

            return Ok(new { mensaje = "Producto eliminado correctamente" });
        }
    }
}