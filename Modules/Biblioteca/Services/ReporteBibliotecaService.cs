using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Biblioteca.DTOs;

namespace MiniErp.Backend.Modules.Biblioteca.Services
{
    public class ReporteBibliotecaService
    {
        private readonly ApplicationDbContext _context;

        public ReporteBibliotecaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ReporteLibrosEntregaDTO>> LibrosEntregaPorDiaAsync(DateTime fecha)
        {
            return await _context.DetallePrestamo
                .Join(_context.Prestamos,
                    d => d.IdPrestamo,
                    p => p.IdPrestamo,
                    (d, p) => new { d, p })
                .Join(_context.Libros,
                    dp => dp.d.IdLibro,
                    l => l.IdLibro,
                    (dp, l) => new { dp.d, dp.p, l })
                .Where(x => x.d.FechaEntrega.Date == fecha.Date)
                .Select(x => new ReporteLibrosEntregaDTO
                {
                    NumeroPrestamo = x.p.NumeroPrestamo,
                    Libro = x.l.Titulo,
                    Cantidad = x.d.Cantidad,
                    FechaEntrega = x.d.FechaEntrega,
                    ValorUnitario = x.d.ValorUnitario,
                    Subtotal = x.d.Subtotal,
                    Estado = x.p.Estado
                })
                .OrderBy(x => x.Libro)
                .ToListAsync();
        }

        public async Task<List<ReporteLibrosAutoresDTO>> ReporteCruzadoLibrosAutoresAsync(DateTime desde, DateTime hasta)
        {
            return await _context.DetallePrestamo
                .Join(_context.Prestamos,
                    d => d.IdPrestamo,
                    p => p.IdPrestamo,
                    (d, p) => new { d, p })
                .Join(_context.Libros,
                    dp => dp.d.IdLibro,
                    l => l.IdLibro,
                    (dp, l) => new { dp.d, dp.p, l })
                .Join(_context.Autores,
                    dpl => dpl.l.IdAutor,
                    a => a.IdAutor,
                    (dpl, a) => new { dpl.d, dpl.p, dpl.l, a })
                .Where(x => x.p.FechaPrestamo.Date >= desde.Date &&
                            x.p.FechaPrestamo.Date <= hasta.Date)
                .GroupBy(x => new
                {
                    Autor = x.a.Nombre + " " + x.a.Apellido,
                    Libro = x.l.Titulo
                })
                .Select(g => new ReporteLibrosAutoresDTO
                {
                    Autor = g.Key.Autor,
                    Libro = g.Key.Libro,
                    CantidadPrestada = g.Sum(x => x.d.Cantidad),
                    TotalGenerado = g.Sum(x => x.d.Subtotal)
                })
                .OrderByDescending(x => x.CantidadPrestada)
                .ToListAsync();
        }
    }
}