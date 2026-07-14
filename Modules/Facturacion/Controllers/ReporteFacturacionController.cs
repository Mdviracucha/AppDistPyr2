using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Facturacion.Services;

namespace MiniErp.Backend.Modules.Facturacion.Controllers
{
    [ApiController]
    [Route("api/facturacion/reportes")]
    public class ReporteFacturacionController : ControllerBase
    {
        private readonly ReporteFacturacionService _service;

        public ReporteFacturacionController(ReporteFacturacionService service)
        {
            _service = service;
        }

        [HttpGet("ventas-cliente")]
        public async Task<IActionResult> VentasPorCliente(
            int idCliente,
            DateTime desde,
            DateTime hasta)
        {
            var resultado = await _service.VentasPorClienteAsync(idCliente, desde, hasta);
            return Ok(resultado);
        }

        [HttpGet("productos-vendidos")]
        public async Task<IActionResult> ProductosVendidos(
            DateTime desde,
            DateTime hasta)
        {
            var resultado = await _service.ProductosVendidosAsync(desde, hasta);
            return Ok(resultado);
        }
    }
}