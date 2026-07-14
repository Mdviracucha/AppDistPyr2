using Microsoft.EntityFrameworkCore;
using MiniErp.Backend.Data;
using MiniErp.Backend.Modules.Biblioteca.DTOs;
using MiniErp.Backend.Modules.Biblioteca.Models;
using MiniErp.Backend.Modules.Biblioteca.Repositories;

namespace MiniErp.Backend.Modules.Biblioteca.Services
{
    public class LibroService
    {
        private readonly LibroRepository _repository;
        private readonly ApplicationDbContext _context;

        public LibroService(LibroRepository repository, ApplicationDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<List<LibroDTO>> ListarAsync()
        {
            var libros = await _repository.ListarAsync();

            return libros.Select(l => new LibroDTO
            {
                IdLibro = l.IdLibro,
                ISBN = l.ISBN,
                Titulo = l.Titulo,
                IdAutor = l.IdAutor,
                ValorPrestamo = l.ValorPrestamo,
                Stock = l.Stock,
                Estado = l.Estado
            }).ToList();
        }

        public async Task<LibroDTO?> BuscarPorIdAsync(int id)
        {
            var libro = await _repository.BuscarPorIdAsync(id);

            if (libro == null)
                return null;

            return new LibroDTO
            {
                IdLibro = libro.IdLibro,
                ISBN = libro.ISBN,
                Titulo = libro.Titulo,
                IdAutor = libro.IdAutor,
                ValorPrestamo = libro.ValorPrestamo,
                Stock = libro.Stock,
                Estado = libro.Estado
            };
        }

        public async Task<LibroDTO> GuardarAsync(LibroDTO dto)
        {
            var autor = await _context.Autores.FirstOrDefaultAsync(a => a.IdAutor == dto.IdAutor);

            if (autor == null)
                throw new Exception("El autor seleccionado no existe.");

            var libro = new Libro
            {
                ISBN = dto.ISBN,
                Titulo = dto.Titulo,
                IdAutor = dto.IdAutor,
                ValorPrestamo = dto.ValorPrestamo,
                Stock = dto.Stock,
                Estado = dto.Estado
            };

            var guardado = await _repository.GuardarAsync(libro);

            dto.IdLibro = guardado.IdLibro;
            return dto;
        }

        public async Task<bool> ActualizarAsync(int id, LibroDTO dto)
        {
            var libro = await _repository.BuscarPorIdAsync(id);

            if (libro == null)
                return false;

            var autor = await _context.Autores.FirstOrDefaultAsync(a => a.IdAutor == dto.IdAutor);

            if (autor == null)
                throw new Exception("El autor seleccionado no existe.");

            libro.ISBN = dto.ISBN;
            libro.Titulo = dto.Titulo;
            libro.IdAutor = dto.IdAutor;
            libro.ValorPrestamo = dto.ValorPrestamo;
            libro.Stock = dto.Stock;
            libro.Estado = dto.Estado;

            return await _repository.ActualizarAsync(libro);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var libro = await _repository.BuscarPorIdAsync(id);

            if (libro == null)
                return false;

            return await _repository.EliminarAsync(libro);
        }
    }
}