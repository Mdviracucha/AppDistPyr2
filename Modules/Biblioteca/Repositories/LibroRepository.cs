using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Biblioteca.Models;

namespace MiniErp.Backend.Modules.Biblioteca.Repositories
{
    public class LibroRepository
    {
        private readonly ApplicationDbContext _context;

        public LibroRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Libro>> ListarAsync()
        {
            return await _context.Libros.ToListAsync();
        }

        public async Task<Libro?> BuscarPorIdAsync(int id)
        {
            return await _context.Libros.FindAsync(id);
        }

        public async Task<Libro> GuardarAsync(Libro libro)
        {
            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();
            return libro;
        }

        public async Task<bool> ActualizarAsync(Libro libro)
        {
            _context.Libros.Update(libro);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(Libro libro)
        {
            _context.Libros.Remove(libro);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}