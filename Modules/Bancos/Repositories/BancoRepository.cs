using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Bancos.Models;

namespace MiniErp.Backend.Modules.Bancos.Repositories
{
    public class BancoRepository
    {
        private readonly ApplicationDbContext _context;

        public BancoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Banco>> ListarAsync()
        {
            return await _context.Bancos.ToListAsync();
        }

        public async Task<Banco?> BuscarPorIdAsync(int id)
        {
            return await _context.Bancos.FindAsync(id);
        }

        public async Task<Banco> GuardarAsync(Banco banco)
        {
            _context.Bancos.Add(banco);
            await _context.SaveChangesAsync();
            return banco;
        }

        public async Task<bool> ActualizarAsync(Banco banco)
        {
            _context.Bancos.Update(banco);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(Banco banco)
        {
            _context.Bancos.Remove(banco);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}