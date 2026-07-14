using MiniErp.Backend.Modules.Bancos.DTOs;
using MiniErp.Backend.Modules.Bancos.Models;
using MiniErp.Backend.Modules.Bancos.Repositories;

namespace MiniErp.Backend.Modules.Bancos.Services
{
    public class TipoMovimientoService
    {
        private readonly TipoMovimientoRepository _repository;

        public TipoMovimientoService(TipoMovimientoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TipoMovimientoDTO>> ListarAsync()
        {
            var tipos = await _repository.ListarAsync();

            return tipos.Select(t => new TipoMovimientoDTO
            {
                IdTipoMovimiento = t.IdTipoMovimiento,
                Nombre = t.Nombre,
                Tipo = t.Tipo,
                Descripcion = t.Descripcion,
                Estado = t.Estado
            }).ToList();
        }

        public async Task<TipoMovimientoDTO?> BuscarPorIdAsync(int id)
        {
            var tipo = await _repository.BuscarPorIdAsync(id);

            if (tipo == null)
                return null;

            return new TipoMovimientoDTO
            {
                IdTipoMovimiento = tipo.IdTipoMovimiento,
                Nombre = tipo.Nombre,
                Tipo = tipo.Tipo,
                Descripcion = tipo.Descripcion,
                Estado = tipo.Estado
            };
        }

        public async Task<TipoMovimientoDTO> GuardarAsync(TipoMovimientoDTO dto)
        {
            var tipo = new TipoMovimiento
            {
                Nombre = dto.Nombre,
                Tipo = dto.Tipo,
                Descripcion = dto.Descripcion,
                Estado = dto.Estado
            };

            var guardado = await _repository.GuardarAsync(tipo);

            dto.IdTipoMovimiento = guardado.IdTipoMovimiento;
            return dto;
        }

        public async Task<bool> ActualizarAsync(int id, TipoMovimientoDTO dto)
        {
            var tipo = await _repository.BuscarPorIdAsync(id);

            if (tipo == null)
                return false;

            tipo.Nombre = dto.Nombre;
            tipo.Tipo = dto.Tipo;
            tipo.Descripcion = dto.Descripcion;
            tipo.Estado = dto.Estado;

            return await _repository.ActualizarAsync(tipo);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var tipo = await _repository.BuscarPorIdAsync(id);

            if (tipo == null)
                return false;

            return await _repository.EliminarAsync(tipo);
        }
    }
}