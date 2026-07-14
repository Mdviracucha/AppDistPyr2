using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Facturacion.DTOs;
using MiniErp.Backend.Modules.Facturacion.Models;
using MiniErp.Backend.Shared.Messaging;

namespace MiniErp.Backend.Modules.Facturacion.Services
{
    public class FacturaService
    {
        private readonly ApplicationDbContext _context;
        private readonly RabbitMQPublisher _publisher;

        public FacturaService(
            ApplicationDbContext context,
            RabbitMQPublisher publisher)
        {
            _context = context;
            _publisher = publisher;
        }

        // =========================================================
        // LISTAR TODAS LAS FACTURAS
        // =========================================================
        public async Task<List<FacturaRespuestaDTO>> ListarFacturasAsync()
        {
            var facturas = await _context.Facturas
                .OrderByDescending(f => f.IdFactura)
                .ToListAsync();

            var respuesta = new List<FacturaRespuestaDTO>();

            foreach (var factura in facturas)
            {
                var cliente = await _context.Clientes
                    .FirstOrDefaultAsync(c =>
                        c.IdCliente == factura.IdCliente);

                var detalles = await _context.DetalleFactura
                    .Where(d => d.IdFactura == factura.IdFactura)
                    .OrderBy(d => d.IdDetalleFactura)
                    .ToListAsync();

                var detalleRespuesta =
                    new List<DetalleFacturaRespuestaDTO>();

                foreach (var detalle in detalles)
                {
                    var producto = await _context.Productos
                        .FirstOrDefaultAsync(p =>
                            p.IdProducto == detalle.IdProducto);

                    detalleRespuesta.Add(
                        new DetalleFacturaRespuestaDTO
                        {
                            IdProducto = detalle.IdProducto,
                            Producto = producto?.Nombre
                                ?? "Producto no encontrado",
                            Cantidad = detalle.Cantidad,
                            PrecioUnitario = detalle.PrecioUnitario,
                            Subtotal = detalle.Subtotal
                        });
                }

                respuesta.Add(new FacturaRespuestaDTO
                {
                    IdFactura = factura.IdFactura,
                    NumeroFactura = factura.NumeroFactura,
                    IdCliente = factura.IdCliente,
                    Cliente = cliente == null
                        ? "Cliente no encontrado"
                        : $"{cliente.Nombres} {cliente.Apellidos}",
                    Fecha = factura.Fecha,
                    IdBanco = factura.IdBanco,
                    FormaPago = factura.FormaPago,
                    Subtotal = factura.Subtotal,
                    Iva = factura.Iva,
                    Total = factura.Total,
                    Estado = factura.Estado,
                    Detalle = detalleRespuesta
                });
            }

            return respuesta;
        }

        // =========================================================
        // BUSCAR FACTURA POR ID
        // =========================================================
        public async Task<FacturaRespuestaDTO?>
            BuscarFacturaPorIdAsync(int id)
        {
            var factura = await _context.Facturas
                .FirstOrDefaultAsync(f => f.IdFactura == id);

            if (factura == null)
                return null;

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c =>
                    c.IdCliente == factura.IdCliente);

            var detalles = await _context.DetalleFactura
                .Where(d => d.IdFactura == factura.IdFactura)
                .OrderBy(d => d.IdDetalleFactura)
                .ToListAsync();

            var detalleRespuesta =
                new List<DetalleFacturaRespuestaDTO>();

            foreach (var detalle in detalles)
            {
                var producto = await _context.Productos
                    .FirstOrDefaultAsync(p =>
                        p.IdProducto == detalle.IdProducto);

                detalleRespuesta.Add(
                    new DetalleFacturaRespuestaDTO
                    {
                        IdProducto = detalle.IdProducto,
                        Producto = producto?.Nombre
                            ?? "Producto no encontrado",
                        Cantidad = detalle.Cantidad,
                        PrecioUnitario = detalle.PrecioUnitario,
                        Subtotal = detalle.Subtotal
                    });
            }

            return new FacturaRespuestaDTO
            {
                IdFactura = factura.IdFactura,
                NumeroFactura = factura.NumeroFactura,
                IdCliente = factura.IdCliente,
                Cliente = cliente == null
                    ? "Cliente no encontrado"
                    : $"{cliente.Nombres} {cliente.Apellidos}",
                Fecha = factura.Fecha,
                IdBanco = factura.IdBanco,
                FormaPago = factura.FormaPago,
                Subtotal = factura.Subtotal,
                Iva = factura.Iva,
                Total = factura.Total,
                Estado = factura.Estado,
                Detalle = detalleRespuesta
            };
        }

        // =========================================================
        // CREAR FACTURA
        // =========================================================
        public async Task<FacturaRespuestaDTO> CrearFacturaAsync(
            FacturaCrearDTO dto)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c =>
                    c.IdCliente == dto.IdCliente);

            if (cliente == null)
            {
                throw new Exception(
                    "El cliente seleccionado no existe.");
            }

            var bancoExiste = await _context.Bancos
                .AnyAsync(b => b.IdBanco == dto.IdBanco);

            if (!bancoExiste)
            {
                throw new Exception(
                    "El banco seleccionado no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.FormaPago))
            {
                throw new Exception(
                    "Debe seleccionar una forma de pago.");
            }

            if (dto.Detalle == null || dto.Detalle.Count == 0)
            {
                throw new Exception(
                    "La factura debe tener al menos un producto.");
            }

            decimal subtotalGeneral = 0;

            var detallesEntidad = new List<DetalleFactura>();

            var detallesRespuesta =
                new List<DetalleFacturaRespuestaDTO>();

            /*
             * Primero se validan todos los productos.
             * Todavía no se guarda nada en la base.
             */
            foreach (var item in dto.Detalle)
            {
                var producto = await _context.Productos
                    .FirstOrDefaultAsync(p =>
                        p.IdProducto == item.IdProducto);

                if (producto == null)
                {
                    throw new Exception(
                        $"El producto con ID {item.IdProducto} no existe.");
                }

                if (!producto.Estado.Equals(
                    "Activo",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        $"El producto {producto.Nombre} no está activo.");
                }

                if (item.Cantidad <= 0)
                {
                    throw new Exception(
                        "La cantidad debe ser mayor a cero.");
                }

                if (producto.Stock < item.Cantidad)
                {
                    throw new Exception(
                        $"Stock insuficiente para el producto " +
                        $"{producto.Nombre}. Disponible: " +
                        $"{producto.Stock}.");
                }

                var subtotalLinea =
                    producto.PrecioUnitario * item.Cantidad;

                subtotalGeneral += subtotalLinea;

                /*
                 * EF Core controla este cambio dentro de
                 * la misma transacción.
                 */
                producto.Stock -= item.Cantidad;

                detallesEntidad.Add(new DetalleFactura
                {
                    IdProducto = producto.IdProducto,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.PrecioUnitario,
                    Subtotal = subtotalLinea
                });

                detallesRespuesta.Add(
                    new DetalleFacturaRespuestaDTO
                    {
                        IdProducto = producto.IdProducto,
                        Producto = producto.Nombre,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = producto.PrecioUnitario,
                        Subtotal = subtotalLinea
                    });
            }

            var iva = Math.Round(
                subtotalGeneral * 0.15m,
                2,
                MidpointRounding.AwayFromZero);

            var total = subtotalGeneral + iva;

            var factura = new Factura
            {
                NumeroFactura =
                    await GenerarNumeroFacturaAsync(),
                IdCliente = cliente.IdCliente,
                Fecha = DateTime.Now,
                IdBanco = dto.IdBanco,
                FormaPago = dto.FormaPago.Trim(),
                Subtotal = subtotalGeneral,
                Iva = iva,
                Total = total,
                Estado = "Pagada"
            };

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                /*
                 * Guardar cabecera.
                 */
                _context.Facturas.Add(factura);
                await _context.SaveChangesAsync();

                /*
                 * Guardar detalle.
                 */
                foreach (var detalle in detallesEntidad)
                {
                    detalle.IdFactura = factura.IdFactura;
                    _context.DetalleFactura.Add(detalle);
                }

                /*
                 * Guarda los detalles y los cambios de stock.
                 */
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            /*
             * La publicación se realiza después de guardar
             * correctamente la factura en MySQL.
             *
             * Como el consumidor automático está desactivado,
             * este mensaje permanecerá pendiente en RabbitMQ
             * hasta presionar "Importar transacciones" en Bancos.
             */
            try
            {
                await _publisher.PublicarPagoBancoAsync(
                    new PagoBancoMessage
                    {
                        Origen = "FACTURACION",
                        NumeroDocumento = factura.NumeroFactura,
                        IdBanco = factura.IdBanco,
                        Valor = factura.Total,
                        FormaPago = factura.FormaPago,
                        Fecha = factura.Fecha
                    });
            }
            catch (Exception ex)
            {
                /*
                 * La factura ya quedó guardada.
                 * Se informa claramente que falló únicamente
                 * la publicación hacia RabbitMQ.
                 */
                throw new Exception(
                    $"La factura {factura.NumeroFactura} fue guardada, " +
                    "pero no se pudo enviar la transacción a RabbitMQ. " +
                    $"Detalle: {ex.Message}");
            }

            return new FacturaRespuestaDTO
            {
                IdFactura = factura.IdFactura,
                NumeroFactura = factura.NumeroFactura,
                IdCliente = factura.IdCliente,
                Cliente =
                    $"{cliente.Nombres} {cliente.Apellidos}",
                Fecha = factura.Fecha,
                IdBanco = factura.IdBanco,
                FormaPago = factura.FormaPago,
                Subtotal = factura.Subtotal,
                Iva = factura.Iva,
                Total = factura.Total,
                Estado = factura.Estado,
                Detalle = detallesRespuesta
            };
        }

        // =========================================================
        // ACTUALIZAR FACTURA Y DETALLE
        // =========================================================
        public async Task<FacturaRespuestaDTO?>
            ActualizarFacturaAsync(
                int id,
                FacturaActualizarDTO dto)
        {
            if (dto.Detalle == null ||
                dto.Detalle.Count == 0)
            {
                throw new Exception(
                    "La factura debe conservar al menos un producto.");
            }

            var factura = await _context.Facturas
                .FirstOrDefaultAsync(f =>
                    f.IdFactura == id);

            if (factura == null)
                return null;

            if (factura.Estado.Equals(
                "Anulada",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "No se puede modificar una factura anulada.");
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c =>
                    c.IdCliente == dto.IdCliente);

            if (cliente == null)
            {
                throw new Exception(
                    "El cliente seleccionado no existe.");
            }

            var bancoExiste = await _context.Bancos
                .AnyAsync(b => b.IdBanco == dto.IdBanco);

            if (!bancoExiste)
            {
                throw new Exception(
                    "El banco seleccionado no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.FormaPago))
            {
                throw new Exception(
                    "Debe seleccionar una forma de pago.");
            }

            /*
             * Evita recibir el mismo producto repetido
             * varias veces en la actualización.
             */
            var productosDuplicados = dto.Detalle
                .GroupBy(d => d.IdProducto)
                .Any(g => g.Count() > 1);

            if (productosDuplicados)
            {
                throw new Exception(
                    "No se puede repetir el mismo producto " +
                    "en el detalle.");
            }

            var detallesAnteriores =
                await _context.DetalleFactura
                    .Where(d =>
                        d.IdFactura == factura.IdFactura)
                    .ToListAsync();

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                /*
                 * Devolver al stock las cantidades
                 * de la versión anterior.
                 */
                foreach (var detalleAnterior
                    in detallesAnteriores)
                {
                    var productoAnterior =
                        await _context.Productos
                            .FirstOrDefaultAsync(p =>
                                p.IdProducto ==
                                detalleAnterior.IdProducto);

                    if (productoAnterior != null)
                    {
                        productoAnterior.Stock +=
                            detalleAnterior.Cantidad;
                    }
                }

                /*
                 * Eliminar el detalle anterior.
                 */
                _context.DetalleFactura.RemoveRange(
                    detallesAnteriores);

                decimal subtotalGeneral = 0;

                var nuevosDetalles =
                    new List<DetalleFactura>();

                var detalleRespuesta =
                    new List<DetalleFacturaRespuestaDTO>();

                /*
                 * Crear el nuevo detalle.
                 */
                foreach (var item in dto.Detalle)
                {
                    if (item.Cantidad <= 0)
                    {
                        throw new Exception(
                            "Todas las cantidades deben ser " +
                            "mayores a cero.");
                    }

                    var producto =
                        await _context.Productos
                            .FirstOrDefaultAsync(p =>
                                p.IdProducto ==
                                item.IdProducto);

                    if (producto == null)
                    {
                        throw new Exception(
                            $"El producto con ID " +
                            $"{item.IdProducto} no existe.");
                    }

                    if (!producto.Estado.Equals(
                        "Activo",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new Exception(
                            $"El producto {producto.Nombre} " +
                            "no está activo.");
                    }

                    /*
                     * El stock anterior ya fue devuelto.
                     * Ahora verificamos la nueva cantidad.
                     */
                    if (producto.Stock < item.Cantidad)
                    {
                        throw new Exception(
                            $"Stock insuficiente para " +
                            $"{producto.Nombre}. Disponible: " +
                            $"{producto.Stock}, solicitado: " +
                            $"{item.Cantidad}.");
                    }

                    var subtotalLinea =
                        producto.PrecioUnitario *
                        item.Cantidad;

                    producto.Stock -= item.Cantidad;

                    subtotalGeneral += subtotalLinea;

                    nuevosDetalles.Add(
                        new DetalleFactura
                        {
                            IdFactura = factura.IdFactura,
                            IdProducto = producto.IdProducto,
                            Cantidad = item.Cantidad,
                            PrecioUnitario =
                                producto.PrecioUnitario,
                            Subtotal = subtotalLinea
                        });

                    detalleRespuesta.Add(
                        new DetalleFacturaRespuestaDTO
                        {
                            IdProducto = producto.IdProducto,
                            Producto = producto.Nombre,
                            Cantidad = item.Cantidad,
                            PrecioUnitario =
                                producto.PrecioUnitario,
                            Subtotal = subtotalLinea
                        });
                }

                var iva = Math.Round(
                    subtotalGeneral * 0.15m,
                    2,
                    MidpointRounding.AwayFromZero);

                var total = subtotalGeneral + iva;

                /*
                 * Actualizar cabecera.
                 */
                factura.IdCliente = dto.IdCliente;
                factura.IdBanco = dto.IdBanco;
                factura.FormaPago =
                    dto.FormaPago.Trim();
                factura.Subtotal = subtotalGeneral;
                factura.Iva = iva;
                factura.Total = total;

                /*
                 * Insertar el nuevo detalle.
                 */
                _context.DetalleFactura.AddRange(
                    nuevosDetalles);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new FacturaRespuestaDTO
                {
                    IdFactura = factura.IdFactura,
                    NumeroFactura =
                        factura.NumeroFactura,
                    IdCliente = factura.IdCliente,
                    Cliente =
                        $"{cliente.Nombres} " +
                        $"{cliente.Apellidos}",
                    Fecha = factura.Fecha,
                    IdBanco = factura.IdBanco,
                    FormaPago = factura.FormaPago,
                    Subtotal = factura.Subtotal,
                    Iva = factura.Iva,
                    Total = factura.Total,
                    Estado = factura.Estado,
                    Detalle = detalleRespuesta
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =========================================================
        // ANULAR FACTURA
        // =========================================================
        public async Task<bool> AnularFacturaAsync(int id)
        {
            var factura = await _context.Facturas
                .FirstOrDefaultAsync(f =>
                    f.IdFactura == id);

            if (factura == null)
                return false;

            if (factura.Estado.Equals(
                "Anulada",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "La factura ya se encuentra anulada.");
            }

            var detalles = await _context.DetalleFactura
                .Where(d =>
                    d.IdFactura == factura.IdFactura)
                .ToListAsync();

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                /*
                 * Devolver productos al stock.
                 */
                foreach (var detalle in detalles)
                {
                    var producto =
                        await _context.Productos
                            .FirstOrDefaultAsync(p =>
                                p.IdProducto ==
                                detalle.IdProducto);

                    if (producto != null)
                    {
                        producto.Stock += detalle.Cantidad;
                    }
                }

                factura.Estado = "Anulada";

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =========================================================
        // GENERAR NÚMERO DE FACTURA
        // =========================================================
        private async Task<string>
            GenerarNumeroFacturaAsync()
        {
            var ultimoId = await _context.Facturas
                .MaxAsync(f => (int?)f.IdFactura) ?? 0;

            var siguienteNumero = ultimoId + 1;

            return $"FAC-{siguienteNumero.ToString("D6")}";
        }
    }
}