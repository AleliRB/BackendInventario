using Factory.Back.DTOs;

namespace Factory.Back.Servicies.Interfaces
{
    public interface ISalidaService
    {
        Task<IEnumerable<SalidaDto>> GetAllAsync();
        Task<SalidaDto?> GetByIdAsync(int id);
        Task<SalidaDto> CreateAsync(SalidaCreateDto dto);
    }
}
