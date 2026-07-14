using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Modules.Facturacion.Models;
using MiniErp.Backend.Modules.Bancos.Models;
using MiniErp.Backend.Modules.Biblioteca.Models;
using MiniErp.Backend.Modules.Seguridad.Models;

namespace MiniErp.Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        //Facturación
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetalleFactura { get; set; }

        //Bancos
        public DbSet<Banco> Bancos { get; set; }
        public DbSet<TipoMovimiento> TiposMovimiento { get; set; }
        public DbSet<MovimientoBancario> MovimientosBancarios { get; set; }

        //Biblioteca
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }
        public DbSet<DetallePrestamo> DetallePrestamo { get; set; }

        // Seguridad
        public DbSet<Usuario> Usuarios { get; set; }

    }
}