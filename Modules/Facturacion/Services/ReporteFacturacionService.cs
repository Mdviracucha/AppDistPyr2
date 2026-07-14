using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Facturacion.DTOs;

namespace MiniErp.Backend.Modules.Facturacion.Services
{
    public class ReporteFacturacionService
    {
        private readonly ApplicationDbContext _context;

        public ReporteFacturacionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ReporteVentasClienteDTO>> VentasPorClienteAsync(int idCliente, DateTime desde, DateTime hasta)
        {
            return await _context.Facturas
                .Where(f => f.IdCliente == idCliente &&
                            f.Fecha.Date >= desde.Date &&
                            f.Fecha.Date <= hasta.Date)
                .Join(_context.Clientes,
                    f => f.IdCliente,
                    c => c.IdCliente,
                    (f, c) => new ReporteVentasClienteDTO
                    {
                        IdFactura = f.IdFactura,
                        NumeroFactura = f.NumeroFactura,
                        Cliente = c.Nombres + " " + c.Apellidos,
                        Fecha = f.Fecha,
                        Subtotal = f.Subtotal,
                        Iva = f.Iva,
                        Total = f.Total,
                        Estado = f.Estado
                    })
                .OrderByDescending(r => r.Fecha)
                .ToListAsync();
        }

        public async Task<List<ReporteProductosVendidosDTO>> ProductosVendidosAsync(DateTime desde, DateTime hasta)
        {
            return await _context.DetalleFactura
                .Join(_context.Facturas,
                    d => d.IdFactura,
                    f => f.IdFactura,
                    (d, f) => new { d, f })
                .Join(_context.Productos,
                    df => df.d.IdProducto,
                    p => p.IdProducto,
                    (df, p) => new { df.d, df.f, p })
                .Where(x => x.f.Fecha.Date >= desde.Date &&
                            x.f.Fecha.Date <= hasta.Date &&
                            x.f.Estado != "Anulada")
                .GroupBy(x => new { x.p.IdProducto, x.p.Nombre })
                .Select(g => new ReporteProductosVendidosDTO
                {
                    IdProducto = g.Key.IdProducto,
                    Producto = g.Key.Nombre,
                    CantidadVendida = g.Sum(x => x.d.Cantidad),
                    TotalVendido = g.Sum(x => x.d.Subtotal)
                })
                .OrderByDescending(r => r.CantidadVendida)
                .ToListAsync();
        }
    }
}