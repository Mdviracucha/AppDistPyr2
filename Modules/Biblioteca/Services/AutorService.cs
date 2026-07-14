using MiniErp.Backend.Modules.Biblioteca.DTOs;
using MiniErp.Backend.Modules.Biblioteca.Models;
using MiniErp.Backend.Modules.Biblioteca.Repositories;

namespace MiniErp.Backend.Modules.Biblioteca.Services
{
    public class AutorService
    {
        private readonly AutorRepository _repository;

        public AutorService(AutorRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AutorDTO>> ListarAsync()
        {
            var autores = await _repository.ListarAsync();

            return autores.Select(a => new AutorDTO
            {
                IdAutor = a.IdAutor,
                Nombre = a.Nombre,
                Apellido = a.Apellido
            }).ToList();
        }

        public async Task<AutorDTO?> BuscarPorIdAsync(int id)
        {
            var autor = await _repository.BuscarPorIdAsync(id);

            if (autor == null)
                return null;

            return new AutorDTO
            {
                IdAutor = autor.IdAutor,
                Nombre = autor.Nombre,
                Apellido = autor.Apellido
            };
        }

        public async Task<AutorDTO> GuardarAsync(AutorDTO dto)
        {
            var autor = new Autor
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido
            };

            var guardado = await _repository.GuardarAsync(autor);

            dto.IdAutor = guardado.IdAutor;
            return dto;
        }

        public async Task<bool> ActualizarAsync(int id, AutorDTO dto)
        {
            var autor = await _repository.BuscarPorIdAsync(id);

            if (autor == null)
                return false;

            autor.Nombre = dto.Nombre;
            autor.Apellido = dto.Apellido;

            return await _repository.ActualizarAsync(autor);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var autor = await _repository.BuscarPorIdAsync(id);

            if (autor == null)
                return false;

            return await _repository.EliminarAsync(autor);
        }
    }
}