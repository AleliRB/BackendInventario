using Factory.Back.DTOs;
using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Factory.Back.Servicies.Interfaces;

namespace Factory.Back.Servicies
{

    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly IGenericRepository<Categoria> _categoriaRepository;
        private readonly IGenericRepository<Proveedor> _proveedorRepository;

        public ProductoService(
            IProductoRepository productoRepository,
            IGenericRepository<Categoria> categoriaRepository,
            IGenericRepository<Proveedor> proveedorRepository)
        {
            _productoRepository = productoRepository;
            _categoriaRepository = categoriaRepository;
            _proveedorRepository = proveedorRepository;
        }

        public async Task<IEnumerable<ProductoDto>> GetAllAsync()
        {
            var productos = await _productoRepository.GetAllAsync();
            return productos.Select(p => new ProductoDto
            {
                IdProd = p.IdProd,
                Nombre = p.Nombre,
                Ubicacion = p.Ubicacion,
                Descripcion = p.Descripcion,
                StockTotal = p.StockTotal,
                StockActual = p.StockActual,
                Categoria = p.Categoria?.Descripcion,
                Proveedor = p.Proveedor?.RazonSocial
            });
        }

        public async Task<ProductoDto?> GetByIdAsync(int id)
        {
            var producto = await _productoRepository.GetByIdAsync(id);
            if (producto == null) return null;

            return new ProductoDto
            {
                IdProd = producto.IdProd,
                Nombre = producto.Nombre,
                Ubicacion = producto.Ubicacion,
                Descripcion = producto.Descripcion,
                StockTotal = producto.StockTotal,
                StockActual = producto.StockActual,
                Categoria = producto.Categoria?.Descripcion,
                Proveedor = producto.Proveedor?.RazonSocial
            };
        }

        public async Task<ProductoDto> CreateAsync(ProductoCreateDto dto)
        {
            // Validaciones
            if (!await _categoriaRepository.ExistsAsync(dto.IdCategoria))
                throw new InvalidOperationException("La categoría no existe");

            if (!await _proveedorRepository.ExistsAsync(dto.IdProveedor))
                throw new InvalidOperationException("El proveedor no existe");

            if (dto.StockActual > dto.StockTotal)
                throw new InvalidOperationException("El stock actual no puede ser mayor al stock total");

            var producto = new Productos
            {
                Nombre = dto.Nombre,
                Ubicacion = dto.Ubicacion,
                Descripcion = dto.Descripcion,
                StockTotal = dto.StockTotal,
                StockActual = dto.StockActual,
                IdCategoria = dto.IdCategoria,
                IdProveedor = dto.IdProveedor
            };

            await _productoRepository.AddAsync(producto);

            return new ProductoDto
            {
                IdProd = producto.IdProd,
                Nombre = producto.Nombre,
                Ubicacion = producto.Ubicacion,
                Descripcion = producto.Descripcion,
                StockTotal = producto.StockTotal,
                StockActual = producto.StockActual
            };
        }

        public async Task UpdateAsync(int id, ProductoUpdateDto dto)
        {
            var producto = await _productoRepository.GetByIdAsync(id);
            if (producto == null)
                throw new InvalidOperationException("Producto no encontrado");

            if (!string.IsNullOrEmpty(dto.Nombre))
                producto.Nombre = dto.Nombre;

            if (!string.IsNullOrEmpty(dto.Ubicacion))
                producto.Ubicacion = dto.Ubicacion;

            if (!string.IsNullOrEmpty(dto.Descripcion))
                producto.Descripcion = dto.Descripcion;

            if (dto.StockTotal.HasValue)
                producto.StockTotal = dto.StockTotal.Value;

            if (dto.StockActual.HasValue)
            {
                if (dto.StockActual.Value > producto.StockTotal)
                    throw new InvalidOperationException("El stock actual no puede ser mayor al stock total");
                producto.StockActual = dto.StockActual.Value;
            }

            if (dto.IdCategoria.HasValue)
            {
                if (!await _categoriaRepository.ExistsAsync(dto.IdCategoria.Value))
                    throw new InvalidOperationException("La categoría no existe");
                producto.IdCategoria = dto.IdCategoria.Value;
            }

            if (dto.IdProveedor.HasValue)
            {
                if (!await _proveedorRepository.ExistsAsync(dto.IdProveedor.Value))
                    throw new InvalidOperationException("El proveedor no existe");
                producto.IdProveedor = dto.IdProveedor.Value;
            }

            await _productoRepository.UpdateAsync(producto);
        }

        public async Task DeleteAsync(int id)
        {
            if (!await _productoRepository.ExistsAsync(id))
                throw new InvalidOperationException("Producto no encontrado");

            await _productoRepository.DeleteAsync(id);
        }

        public async Task ModificarStockAsync(int id, int cantidad)
        {
            var producto = await _productoRepository.GetByIdAsync(id);
            if (producto == null)
                throw new InvalidOperationException("Producto no encontrado");

            var nuevoStock = producto.StockActual + cantidad;

            if (nuevoStock < 0)
                throw new InvalidOperationException("No hay suficiente stock");

            if (nuevoStock > producto.StockTotal)
                throw new InvalidOperationException("El stock excede el total permitido");

            await _productoRepository.ActualizarStockAsync(id, cantidad);
        }
    }
}
