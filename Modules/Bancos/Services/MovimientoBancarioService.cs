using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Bancos.DTOs;
using MiniErp.Backend.Modules.Bancos.Models;

namespace MiniErp.Backend.Modules.Bancos.Services
{
    public class MovimientoBancarioService
    {
        private readonly ApplicationDbContext _context;

        public MovimientoBancarioService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<MovimientoBancarioRespuestaDTO>> ListarAsync()
        {
            return await _context.MovimientosBancarios
                .Join(_context.Bancos,
                    m => m.IdBanco,
                    b => b.IdBanco,
                    (m, b) => new { m, b })
                .Join(_context.TiposMovimiento,
                    mb => mb.m.IdTipoMovimiento,
                    t => t.IdTipoMovimiento,
                    (mb, t) => new MovimientoBancarioRespuestaDTO
                    {
                        IdMovimiento = mb.m.IdMovimiento,
                        Banco = mb.b.NombreBanco,
                        TipoMovimiento = t.Nombre,
                        Origen = mb.m.Origen,
                        NumeroDocumento = mb.m.NumeroDocumento,
                        Valor = mb.m.Valor,
                        Fecha = mb.m.Fecha,
                        Estado = mb.m.Estado
                    })
                .OrderByDescending(x => x.Fecha)
                .ToListAsync();
        }

        public async Task<MovimientoBancarioRespuestaDTO> RegistrarMovimientoAsync(MovimientoBancarioCrearDTO dto)
        {
            var banco = await _context.Bancos.FirstOrDefaultAsync(b => b.IdBanco == dto.IdBanco);

            if (banco == null)
                throw new Exception("El banco seleccionado no existe.");

            if (banco.Estado.ToLower() != "activo")
                throw new Exception("El banco seleccionado no está activo.");

            var tipo = await _context.TiposMovimiento.FirstOrDefaultAsync(t => t.IdTipoMovimiento == dto.IdTipoMovimiento);

            if (tipo == null)
                throw new Exception("El tipo de movimiento no existe.");

            if (tipo.Estado.ToLower() != "activo")
                throw new Exception("El tipo de movimiento no está activo.");

            if (dto.Valor <= 0)
                throw new Exception("El valor debe ser mayor a cero.");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var movimiento = new MovimientoBancario
                {
                    IdBanco = dto.IdBanco,
                    IdTipoMovimiento = dto.IdTipoMovimiento,
                    Origen = dto.Origen,
                    NumeroDocumento = dto.NumeroDocumento,
                    Valor = dto.Valor,
                    Fecha = DateTime.Now,
                    Estado = "Confirmado"
                };

                _context.MovimientosBancarios.Add(movimiento);

                if (tipo.Tipo.ToLower() == "ingreso")
                    banco.Saldo += dto.Valor;
                else
                    banco.Saldo -= dto.Valor;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new MovimientoBancarioRespuestaDTO
                {
                    IdMovimiento = movimiento.IdMovimiento,
                    Banco = banco.NombreBanco,
                    TipoMovimiento = tipo.Nombre,
                    Origen = movimiento.Origen,
                    NumeroDocumento = movimiento.NumeroDocumento,
                    Valor = movimiento.Valor,
                    Fecha = movimiento.Fecha,
                    Estado = movimiento.Estado
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}