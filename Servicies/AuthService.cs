using Factory.Back.DTOs;
using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Factory.Back.Servicies.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Factory.Back.Servicies
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var usuario = await _usuarioRepository.GetByNombreAsync(loginDto.Nombre);

            if (usuario == null || usuario.EstadoUser != "Activo")
                return null;

            // Verificar contraseña (en producción usar BCrypt)
            if (!VerificarContraseña(loginDto.Contraseña, usuario.Contraseña))
                return null;

            var token = GenerateJwtToken(usuario);

            return new LoginResponseDto
            {
                IdUser = usuario.IdUser,
                Nombre = usuario.Nombre,
                TipoUsuario = usuario.TipoUsuario,
                Token = token,
                Empleado = usuario.Empleado != null ? new EmpleadoDto
                {
                    IdEmp = usuario.Empleado.IdEmp,
                    Nombre = usuario.Empleado.Nombre,
                    Apellido = usuario.Empleado.Apellido,
                    Dni = usuario.Empleado.Dni,
                    Telefono = usuario.Empleado.Telefono,
                    Email = usuario.Empleado.Email,
                    Direccion = usuario.Empleado.Direccion
                } : null
            };
        }

        public string GenerateJwtToken(Usuario usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUser.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Role, usuario.TipoUsuario)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private bool VerificarContraseña(string contraseñaIngresada, string contraseñaHash)
        {
            // IMPORTANTE: En producción usar BCrypt.Net-Next
            // return BCrypt.Net.BCrypt.Verify(contraseñaIngresada, contraseñaHash);
            return contraseñaIngresada == contraseñaHash; // Solo para desarrollo
        }
    }
}
