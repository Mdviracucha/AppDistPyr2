using MiniErp.Backend.Modules.Bancos.DTOs;
using MiniErp.Backend.Modules.Bancos.Models;
using MiniErp.Backend.Modules.Bancos.Repositories;

namespace MiniErp.Backend.Modules.Bancos.Services
{
    public class BancoService
    {
        private readonly BancoRepository _repository;

        public BancoService(BancoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<BancoDTO>> ListarAsync()
        {
            var bancos = await _repository.ListarAsync();

            return bancos.Select(b => new BancoDTO
            {
                IdBanco = b.IdBanco,
                NombreBanco = b.NombreBanco,
                NumeroCuenta = b.NumeroCuenta,
                TipoCuenta = b.TipoCuenta,
                Saldo = b.Saldo,
                Estado = b.Estado
            }).ToList();
        }

        public async Task<BancoDTO?> BuscarPorIdAsync(int id)
        {
            var banco = await _repository.BuscarPorIdAsync(id);

            if (banco == null)
                return null;

            return new BancoDTO
            {
                IdBanco = banco.IdBanco,
                NombreBanco = banco.NombreBanco,
                NumeroCuenta = banco.NumeroCuenta,
                TipoCuenta = banco.TipoCuenta,
                Saldo = banco.Saldo,
                Estado = banco.Estado
            };
        }

        public async Task<BancoDTO> GuardarAsync(BancoDTO dto)
        {
            var banco = new Banco
            {
                NombreBanco = dto.NombreBanco,
                NumeroCuenta = dto.NumeroCuenta,
                TipoCuenta = dto.TipoCuenta,
                Saldo = dto.Saldo,
                Estado = dto.Estado
            };

            var guardado = await _repository.GuardarAsync(banco);

            dto.IdBanco = guardado.IdBanco;
            return dto;
        }

        public async Task<bool> ActualizarAsync(int id, BancoDTO dto)
        {
            var banco = await _repository.BuscarPorIdAsync(id);

            if (banco == null)
                return false;

            banco.NombreBanco = dto.NombreBanco;
            banco.NumeroCuenta = dto.NumeroCuenta;
            banco.TipoCuenta = dto.TipoCuenta;
            banco.Saldo = dto.Saldo;
            banco.Estado = dto.Estado;

            return await _repository.ActualizarAsync(banco);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var banco = await _repository.BuscarPorIdAsync(id);

            if (banco == null)
                return false;

            return await _repository.EliminarAsync(banco);
        }
    }
}