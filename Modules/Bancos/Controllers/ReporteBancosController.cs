using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Bancos.Services;

namespace MiniErp.Backend.Modules.Bancos.Controllers
{
    [ApiController]
    [Route("api/bancos/reportes")]
    public class ReporteBancosController : ControllerBase
    {
        private readonly ReporteBancosService _service;

        public ReporteBancosController(ReporteBancosService service)
        {
            _service = service;
        }

        [HttpGet("movimientos-banco")]
        public async Task<IActionResult> MovimientosPorBanco(
            int idBanco,
            DateTime desde,
            DateTime hasta)
        {
            var resultado = await _service.MovimientosPorBancoAsync(idBanco, desde, hasta);
            return Ok(resultado);
        }

        [HttpGet("saldos")]
        public async Task<IActionResult> Saldos()
        {
            var resultado = await _service.SaldosBancosAsync();
            return Ok(resultado);
        }
    }
}