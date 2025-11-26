using Factory.Back.DTOs;
using Factory.Back.Entidades;

namespace Factory.Back.Servicies.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);
        string GenerateJwtToken(Usuario usuario);
    }
}
