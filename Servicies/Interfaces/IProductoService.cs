using Factory.Back.DTOs;

namespace Factory.Back.Servicies.Interfaces
{
    public interface IProductoService
    {
        Task<IEnumerable<ProductoDto>> GetAllAsync();
        Task<ProductoDto?> GetByIdAsync(int id);
        Task<ProductoDto> CreateAsync(ProductoCreateDto dto);
        Task UpdateAsync(int id, ProductoUpdateDto dto);
        Task DeleteAsync(int id);
        Task ModificarStockAsync(int id, int cantidad);
    }
}
