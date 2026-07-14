using MiniErp.Backend.Modules.Facturacion.DTOs;
using MiniErp.Backend.Modules.Facturacion.Models;
using MiniErp.Backend.Modules.Facturacion.Repositories;

namespace MiniErp.Backend.Modules.Facturacion.Services
{
    public class ProductoService
    {
        private readonly ProductoRepository _repository;

        public ProductoService(ProductoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductoDTO>> ListarAsync()
        {
            var productos = await _repository.ListarAsync();

            return productos.Select(p => new ProductoDTO
            {
                IdProducto = p.IdProducto,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                PrecioUnitario = p.PrecioUnitario,
                Stock = p.Stock,
                Estado = p.Estado
            }).ToList();
        }

        public async Task<ProductoDTO?> BuscarPorIdAsync(int id)
        {
            var producto = await _repository.BuscarPorIdAsync(id);

            if (producto == null)
                return null;

            return new ProductoDTO
            {
                IdProducto = producto.IdProducto,
                Codigo = producto.Codigo,
                Nombre = producto.Nombre,
                PrecioUnitario = producto.PrecioUnitario,
                Stock = producto.Stock,
                Estado = producto.Estado
            };
        }

        public async Task<ProductoDTO> GuardarAsync(ProductoDTO dto)
        {
            var producto = new Producto
            {
                Codigo = dto.Codigo,
                Nombre = dto.Nombre,
                PrecioUnitario = dto.PrecioUnitario,
                Stock = dto.Stock,
                Estado = dto.Estado
            };

            var guardado = await _repository.GuardarAsync(producto);

            dto.IdProducto = guardado.IdProducto;
            return dto;
        }

        public async Task<bool> ActualizarAsync(int id, ProductoDTO dto)
        {
            var producto = await _repository.BuscarPorIdAsync(id);

            if (producto == null)
                return false;

            producto.Codigo = dto.Codigo;
            producto.Nombre = dto.Nombre;
            producto.PrecioUnitario = dto.PrecioUnitario;
            producto.Stock = dto.Stock;
            producto.Estado = dto.Estado;

            return await _repository.ActualizarAsync(producto);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var producto = await _repository.BuscarPorIdAsync(id);

            if (producto == null)
                return false;

            return await _repository.EliminarAsync(producto);
        }
    }
}