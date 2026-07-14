using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Bancos.DTOs;
using MiniErp.Backend.Modules.Bancos.Services;
using MiniErp.Backend.Shared.Messaging;

namespace MiniErp.Backend.Modules.Bancos.Controllers
{
    [ApiController]
    [Route("api/bancos/movimientos")]
    public class MovimientoBancarioController : ControllerBase
    {
        private readonly MovimientoBancarioService _service;
        private readonly RabbitMQImportService _importService;

        public MovimientoBancarioController(
            MovimientoBancarioService service,
            RabbitMQImportService importService)
        {
            _service = service;
            _importService = importService;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await _service.ListarAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(
            [FromBody] MovimientoBancarioCrearDTO dto)
        {
            try
            {
                var movimiento =
                    await _service.RegistrarMovimientoAsync(dto);

                return Ok(movimiento);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpGet("cola-pendientes")]
        public async Task<IActionResult> ConsultarPendientes()
        {
            try
            {
                var pendientes =
                    await _importService.ConsultarPendientesAsync();

                return Ok(new
                {
                    cola = "pagos_bancos",
                    mensajesPendientes = pendientes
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

        [HttpPost("importar-cola")]
        public async Task<IActionResult> ImportarCola()
        {
            try
            {
                var resultado =
                    await _importService.ImportarAsync();

                return Ok(resultado);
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