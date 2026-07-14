using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Facturacion.DTOs;
using MiniErp.Backend.Modules.Facturacion.Services;

namespace MiniErp.Backend.Modules.Facturacion.Controllers
{
    [ApiController]
    [Route("api/facturacion/facturas")]
    public class FacturaController : ControllerBase
    {
        private readonly FacturaService _service;

        public FacturaController(FacturaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var facturas = await _service.ListarFacturasAsync();
            return Ok(facturas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var factura = await _service.BuscarFacturaPorIdAsync(id);

            if (factura == null)
                return NotFound();

            return Ok(factura);
        }

        [HttpPut("{id}/anular")]
        public async Task<IActionResult> Anular(int id)
        {
            try
            {
                var anulado = await _service.AnularFacturaAsync(id);

                if (!anulado)
                    return NotFound();

                return Ok(new
                {
                    mensaje = "Factura anulada correctamente"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearFactura([FromBody] FacturaCrearDTO dto)
        {
            try
            {
                var factura = await _service.CrearFacturaAsync(dto);
                return Ok(factura);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }
    }
}