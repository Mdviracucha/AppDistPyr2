using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Biblioteca.Models;

namespace MiniErp.Backend.Modules.Biblioteca.Repositories
{
    public class AutorRepository
    {
        private readonly ApplicationDbContext _context;

        public AutorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Autor>> ListarAsync()
        {
            return await _context.Autores.ToListAsync();
        }

        public async Task<Autor?> BuscarPorIdAsync(int id)
        {
            return await _context.Autores.FindAsync(id);
        }

        public async Task<Autor> GuardarAsync(Autor autor)
        {
            _context.Autores.Add(autor);
            await _context.SaveChangesAsync();
            return autor;
        }

        public async Task<bool> ActualizarAsync(Autor autor)
        {
            _context.Autores.Update(autor);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(Autor autor)
        {
            _context.Autores.Remove(autor);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}