using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Biblioteca.DTOs;
using MiniErp.Backend.Modules.Biblioteca.Models;
using MiniErp.Backend.Shared.Messaging;

namespace MiniErp.Backend.Modules.Biblioteca.Services
{
    public class PrestamoService
    {
        private readonly ApplicationDbContext _context;
        private readonly RabbitMQPublisher _publisher;

        public PrestamoService(ApplicationDbContext context, RabbitMQPublisher publisher)
        {
            _context = context;
            _publisher = publisher;
        }

        public async Task<PrestamoRespuestaDTO> CrearPrestamoAsync(PrestamoCrearDTO dto)
        {
            if (dto.Detalle == null || dto.Detalle.Count == 0)
                throw new Exception("El préstamo debe tener al menos un libro.");

            decimal subtotalGeneral = 0;

            var detallesEntidad = new List<DetallePrestamo>();
            var detallesRespuesta = new List<DetallePrestamoRespuestaDTO>();

            foreach (var item in dto.Detalle)
            {
                var libro = await _context.Libros
                    .FirstOrDefaultAsync(l => l.IdLibro == item.IdLibro);

                if (libro == null)
                    throw new Exception($"El libro con ID {item.IdLibro} no existe.");

                if (libro.Estado.ToLower() != "activo")
                    throw new Exception($"El libro {libro.Titulo} no está activo.");

                if (item.Cantidad <= 0)
                    throw new Exception("La cantidad debe ser mayor a cero.");

                if (libro.Stock < item.Cantidad)
                    throw new Exception($"Stock insuficiente para el libro {libro.Titulo}.");

                var subtotalLinea = libro.ValorPrestamo * item.Cantidad;

                subtotalGeneral += subtotalLinea;
                libro.Stock -= item.Cantidad;

                detallesEntidad.Add(new DetallePrestamo
                {
                    IdLibro = libro.IdLibro,
                    Cantidad = item.Cantidad,
                    FechaEntrega = item.FechaEntrega,
                    ValorUnitario = libro.ValorPrestamo,
                    Subtotal = subtotalLinea
                });

                detallesRespuesta.Add(new DetallePrestamoRespuestaDTO
                {
                    Libro = libro.Titulo,
                    Cantidad = item.Cantidad,
                    FechaEntrega = item.FechaEntrega,
                    ValorUnitario = libro.ValorPrestamo,
                    Subtotal = subtotalLinea
                });
            }

            var iva = Math.Round(subtotalGeneral * 0.15m, 2);
            var total = subtotalGeneral + iva;

            var prestamo = new Prestamo
            {
                NumeroPrestamo = await GenerarNumeroPrestamoAsync(),
                FechaPrestamo = DateTime.Now,
                Descripcion = dto.Descripcion,
                IdBanco = dto.IdBanco,
                Subtotal = subtotalGeneral,
                Iva = iva,
                Total = total,
                Estado = "Pagado"
            };

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.Prestamos.Add(prestamo);
                await _context.SaveChangesAsync();

                foreach (var detalle in detallesEntidad)
                {
                    detalle.IdPrestamo = prestamo.IdPrestamo;
                    _context.DetallePrestamo.Add(detalle);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await _publisher.PublicarPagoBancoAsync(new PagoBancoMessage
                {
                    Origen = "BIBLIOTECA",
                    NumeroDocumento = prestamo.NumeroPrestamo,
                    IdBanco = prestamo.IdBanco,
                    Valor = prestamo.Total,
                    FormaPago = "Transferencia",
                    Fecha = prestamo.FechaPrestamo
                });

                return new PrestamoRespuestaDTO
                {
                    IdPrestamo = prestamo.IdPrestamo,
                    NumeroPrestamo = prestamo.NumeroPrestamo,
                    FechaPrestamo = prestamo.FechaPrestamo,
                    Descripcion = prestamo.Descripcion,
                    IdBanco = prestamo.IdBanco,
                    Subtotal = prestamo.Subtotal,
                    Iva = prestamo.Iva,
                    Total = prestamo.Total,
                    Estado = prestamo.Estado,
                    Detalle = detallesRespuesta
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<PrestamoRespuestaDTO>> ListarPrestamosAsync()
        {
            var prestamos = await _context.Prestamos
                .OrderByDescending(p => p.IdPrestamo)
                .ToListAsync();

            var respuesta = new List<PrestamoRespuestaDTO>();

            foreach (var prestamo in prestamos)
            {
                var detalles = await _context.DetallePrestamo
                    .Where(d => d.IdPrestamo == prestamo.IdPrestamo)
                    .ToListAsync();

                var detalleRespuesta = new List<DetallePrestamoRespuestaDTO>();

                foreach (var detalle in detalles)
                {
                    var libro = await _context.Libros
                        .FirstOrDefaultAsync(l => l.IdLibro == detalle.IdLibro);

                    detalleRespuesta.Add(new DetallePrestamoRespuestaDTO
                    {
                        Libro = libro?.Titulo ?? "Libro no encontrado",
                        Cantidad = detalle.Cantidad,
                        FechaEntrega = detalle.FechaEntrega,
                        ValorUnitario = detalle.ValorUnitario,
                        Subtotal = detalle.Subtotal
                    });
                }

                respuesta.Add(new PrestamoRespuestaDTO
                {
                    IdPrestamo = prestamo.IdPrestamo,
                    NumeroPrestamo = prestamo.NumeroPrestamo,
                    FechaPrestamo = prestamo.FechaPrestamo,
                    Descripcion = prestamo.Descripcion,
                    IdBanco = prestamo.IdBanco,
                    Subtotal = prestamo.Subtotal,
                    Iva = prestamo.Iva,
                    Total = prestamo.Total,
                    Estado = prestamo.Estado,
                    Detalle = detalleRespuesta
                });
            }

            return respuesta;
        }

        private async Task<string> GenerarNumeroPrestamoAsync()
        {
            var totalPrestamos = await _context.Prestamos.CountAsync() + 1;
            return $"PRE-{totalPrestamos.ToString("D6")}";
        }
    }
}