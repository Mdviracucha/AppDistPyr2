using MiniErp.Backend.Modules.Seguridad.DTOs;
using MiniErp.Backend.Modules.Seguridad.Models;
using MiniErp.Backend.Modules.Seguridad.Repositories;

namespace MiniErp.Backend.Modules.Seguridad.Services
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _repository;

        public UsuarioService(UsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<UsuarioDTO>> ListarAsync()
        {
            var lista = await _repository.ListarAsync();

            return lista.Select(x => new UsuarioDTO
            {
                IdUsuario = x.IdUsuario,
                Nombre = x.Nombre,
                Correo = x.Correo,
                Password = x.Password,
                Rol = x.Rol
            }).ToList();
        }

        public async Task<UsuarioDTO?> BuscarAsync(int id)
        {
            var usuario = await _repository.BuscarPorIdAsync(id);

            if (usuario == null)
                return null;

            return new UsuarioDTO
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Correo = usuario.Correo,
                Password = usuario.Password,
                Rol = usuario.Rol
            };
        }

        public async Task<UsuarioDTO> GuardarAsync(UsuarioDTO dto)
        {
            var existe = await _repository.BuscarPorCorreoAsync(dto.Correo);

            if (existe != null)
                throw new Exception("El correo ya existe.");

            var usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Correo = dto.Correo,
                Password = dto.Password,
                Rol = dto.Rol
            };

            await _repository.GuardarAsync(usuario);

            dto.IdUsuario = usuario.IdUsuario;

            return dto;
        }

        public async Task<bool> ActualizarAsync(int id, UsuarioDTO dto)
        {
            var usuario = await _repository.BuscarPorIdAsync(id);

            if (usuario == null)
                return false;

            usuario.Nombre = dto.Nombre;
            usuario.Correo = dto.Correo;
            usuario.Password = dto.Password;
            usuario.Rol = dto.Rol;

            return await _repository.ActualizarAsync(usuario);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var usuario = await _repository.BuscarPorIdAsync(id);

            if (usuario == null)
                return false;

            return await _repository.EliminarAsync(usuario);
        }
    }
}