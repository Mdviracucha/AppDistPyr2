using MiniErp.Backend.Modules.Facturacion.DTOs;
using MiniErp.Backend.Modules.Facturacion.Models;
using MiniErp.Backend.Modules.Facturacion.Repositories;

namespace MiniErp.Backend.Modules.Facturacion.Services
{
    public class ClienteService
    {
        private readonly ClienteRepository _repository;

        public ClienteService(ClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ClienteDTO>> ListarAsync()
        {
            var clientes = await _repository.ListarAsync();

            return clientes.Select(c => new ClienteDTO
            {
                IdCliente = c.IdCliente,
                CedulaRuc = c.CedulaRuc,
                Nombres = c.Nombres,
                Apellidos = c.Apellidos,
                Telefono = c.Telefono,
                Direccion = c.Direccion
            }).ToList();
        }

        public async Task<ClienteDTO?> BuscarPorIdAsync(int id)
        {
            var cliente = await _repository.BuscarPorIdAsync(id);

            if (cliente == null)
                return null;

            return new ClienteDTO
            {
                IdCliente = cliente.IdCliente,
                CedulaRuc = cliente.CedulaRuc,
                Nombres = cliente.Nombres,
                Apellidos = cliente.Apellidos,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion
            };
        }

        public async Task<ClienteDTO> GuardarAsync(ClienteDTO dto)
        {
            var cliente = new Cliente
            {
                CedulaRuc = dto.CedulaRuc,
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                Telefono = dto.Telefono,
                Direccion = dto.Direccion
            };

            var guardado = await _repository.GuardarAsync(cliente);

            dto.IdCliente = guardado.IdCliente;
            return dto;
        }

        public async Task<bool> ActualizarAsync(int id, ClienteDTO dto)
        {
            var cliente = await _repository.BuscarPorIdAsync(id);

            if (cliente == null)
                return false;

            cliente.CedulaRuc = dto.CedulaRuc;
            cliente.Nombres = dto.Nombres;
            cliente.Apellidos = dto.Apellidos;
            cliente.Telefono = dto.Telefono;
            cliente.Direccion = dto.Direccion;

            return await _repository.ActualizarAsync(cliente);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var cliente = await _repository.BuscarPorIdAsync(id);

            if (cliente == null)
                return false;

            return await _repository.EliminarAsync(cliente);
        }
    }
}