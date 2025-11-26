using Factory.Back.DTOs;

namespace Factory.Back.Servicies.Interfaces
{
    public interface IProveedorService
    {
        Task<IEnumerable<ProveedorDto>> GetAllAsync();
        Task<ProveedorDto?> GetByIdAsync(int id);
        Task<ProveedorDto> CreateAsync(ProveedorCreateDto dto);
        Task UpdateAsync(int id, ProveedorUpdateDto dto);
        Task BloquearDesbloquearAsync(int id, bool bloquear);
    }
}
