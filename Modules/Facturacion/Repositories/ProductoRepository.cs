using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Facturacion.Models;

namespace MiniErp.Backend.Modules.Facturacion.Repositories
{
    public class ProductoRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> ListarAsync()
        {
            return await _context.Productos.ToListAsync();
        }

        public async Task<Producto?> BuscarPorIdAsync(int id)
        {
            return await _context.Productos.FindAsync(id);
        }

        public async Task<Producto> GuardarAsync(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task<bool> ActualizarAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(Producto producto)
        {
            _context.Productos.Remove(producto);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}