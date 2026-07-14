using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Bancos.Models;

namespace MiniErp.Backend.Modules.Bancos.Repositories
{
    public class TipoMovimientoRepository
    {
        private readonly ApplicationDbContext _context;

        public TipoMovimientoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TipoMovimiento>> ListarAsync()
        {
            return await _context.TiposMovimiento.ToListAsync();
        }

        public async Task<TipoMovimiento?> BuscarPorIdAsync(int id)
        {
            return await _context.TiposMovimiento.FindAsync(id);
        }

        public async Task<TipoMovimiento> GuardarAsync(TipoMovimiento tipoMovimiento)
        {
            _context.TiposMovimiento.Add(tipoMovimiento);
            await _context.SaveChangesAsync();
            return tipoMovimiento;
        }

        public async Task<bool> ActualizarAsync(TipoMovimiento tipoMovimiento)
        {
            _context.TiposMovimiento.Update(tipoMovimiento);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(TipoMovimiento tipoMovimiento)
        {
            _context.TiposMovimiento.Remove(tipoMovimiento);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}