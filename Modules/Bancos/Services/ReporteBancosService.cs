using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Bancos.DTOs;

namespace MiniErp.Backend.Modules.Bancos.Services
{
    public class ReporteBancosService
    {
        private readonly ApplicationDbContext _context;

        public ReporteBancosService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ReporteMovimientosBancoDTO>> MovimientosPorBancoAsync(int idBanco, DateTime desde, DateTime hasta)
        {
            return await _context.MovimientosBancarios
                .Join(_context.Bancos,
                    m => m.IdBanco,
                    b => b.IdBanco,
                    (m, b) => new { m, b })
                .Where(x => x.m.IdBanco == idBanco &&
                            x.m.Fecha.Date >= desde.Date &&
                            x.m.Fecha.Date <= hasta.Date)
                .Select(x => new ReporteMovimientosBancoDTO
                {
                    Banco = x.b.NombreBanco,
                    Origen = x.m.Origen,
                    NumeroDocumento = x.m.NumeroDocumento,
                    Valor = x.m.Valor,
                    Fecha = x.m.Fecha,
                    Estado = x.m.Estado
                })
                .OrderByDescending(x => x.Fecha)
                .ToListAsync();
        }

        public async Task<List<ReporteSaldoBancoDTO>> SaldosBancosAsync()
        {
            return await _context.Bancos
                .Select(b => new ReporteSaldoBancoDTO
                {
                    IdBanco = b.IdBanco,
                    Banco = b.NombreBanco,
                    NumeroCuenta = b.NumeroCuenta,
                    TipoCuenta = b.TipoCuenta,
                    Saldo = b.Saldo,
                    Estado = b.Estado
                })
                .OrderBy(x => x.Banco)
                .ToListAsync();
        }
    }
}