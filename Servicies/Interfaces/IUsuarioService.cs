using Factory.Back.DTOs;

namespace Factory.Back.Servicies.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDTO>> GetAllAsync();
        Task<UsuarioDTO?> GetByIdAsync(int id);
        Task<UsuarioDTO> CreateAsync(UsuarioCreateDto dto);
        Task UpdateAsync(int id, UsuarioUpdateDto dto);
        Task ActivarDesactivarAsync(int id, bool activar);
        Task CambiarContraseñaAsync(int id, string nuevaContraseña);
    }
}
