using Microsoft.AspNetCore.Mvc;
using MiniErp.Backend.Modules.Biblioteca.Services;

namespace MiniErp.Backend.Modules.Biblioteca.Controllers
{
    [ApiController]
    [Route("api/biblioteca/reportes")]
    public class ReporteBibliotecaController : ControllerBase
    {
        private readonly ReporteBibliotecaService _service;

        public ReporteBibliotecaController(ReporteBibliotecaService service)
        {
            _service = service;
        }

        [HttpGet("libros-entrega-dia")]
        public async Task<IActionResult> LibrosEntregaPorDia(DateTime fecha)
        {
            var resultado = await _service.LibrosEntregaPorDiaAsync(fecha);
            return Ok(resultado);
        }

        [HttpGet("libros-autores")]
        public async Task<IActionResult> LibrosAutores(DateTime desde, DateTime hasta)
        {
            var resultado = await _service.ReporteCruzadoLibrosAutoresAsync(desde, hasta);
            return Ok(resultado);
        }
    }
}