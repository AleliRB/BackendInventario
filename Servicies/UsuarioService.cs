using Factory.Back.DTOs;
using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Factory.Back.Servicies.Interfaces;

namespace Factory.Back.Servicies
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IGenericRepository<Empleado> _empleadoRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository, IGenericRepository<Empleado> empleadoRepository)
        {
            _usuarioRepository = usuarioRepository;
            _empleadoRepository = empleadoRepository;
        }

        public async Task<IEnumerable<UsuarioDTO>> GetAllAsync()
        {
            var usuarios = await _usuarioRepository.GetAllAsync();
            return usuarios.Select(u => new UsuarioDTO
            {
                IdUser = u.IdUser,
                Nombre = u.Nombre,
                TipoUsuario = u.TipoUsuario,
                EstadoUser = u.EstadoUser,
                Empleado = u.Empleado != null ? new EmpleadoDto
                {
                    IdEmp = u.Empleado.IdEmp,
                    Nombre = u.Empleado.Nombre,
                    Apellido = u.Empleado.Apellido,
                    Dni = u.Empleado.Dni,
                    Telefono = u.Empleado.Telefono,
                    Email = u.Empleado.Email,
                    Direccion = u.Empleado.Direccion,
                    TipoEmpleado = u.Empleado.TipoEmpleado?.Nombre
                } : null
            });
        }

        public async Task<UsuarioDTO?> GetByIdAsync(int id)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null) return null;

            return new UsuarioDTO
            {
                IdUser = usuario.IdUser,
                Nombre = usuario.Nombre,
                TipoUsuario = usuario.TipoUsuario,
                EstadoUser = usuario.EstadoUser,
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

        public async Task<UsuarioDTO> CreateAsync(UsuarioCreateDto dto)
        {
            // Validaciones
            if (await _usuarioRepository.NombreExistsAsync(dto.Nombre))
                throw new InvalidOperationException("El nombre de usuario ya existe");

            if (!await _empleadoRepository.ExistsAsync(dto.IdEmp))
                throw new InvalidOperationException("El empleado no existe");

            if (dto.TipoUsuario != "Administrador" && dto.TipoUsuario != "Almacenero" && dto.TipoUsuario != "Secretariado")
                throw new InvalidOperationException("Tipo de usuario inválido");

            // IMPORTANTE: En producción hashear la contraseña
            // var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Contraseña);

            var usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Contraseña = dto.Contraseña, // passwordHash en producción
                TipoUsuario = dto.TipoUsuario,
                EstadoUser = "Activo",
                IdEmp = dto.IdEmp
            };

            await _usuarioRepository.AddAsync(usuario);

            return new UsuarioDTO
            {
                IdUser = usuario.IdUser,
                Nombre = usuario.Nombre,
                TipoUsuario = usuario.TipoUsuario,
                EstadoUser = usuario.EstadoUser
            };
        }

        public async Task UpdateAsync(int id, UsuarioUpdateDto dto)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado");

            if (!string.IsNullOrEmpty(dto.Nombre))
            {
                if (await _usuarioRepository.NombreExistsAsync(dto.Nombre, id))
                    throw new InvalidOperationException("El nombre de usuario ya existe");
                usuario.Nombre = dto.Nombre;
            }

            if (!string.IsNullOrEmpty(dto.TipoUsuario))
            {
                if (dto.TipoUsuario != "Administrador" && dto.TipoUsuario != "Almacenero" && dto.TipoUsuario != "Secretariado")
                    throw new InvalidOperationException("Tipo de usuario inválido");
                usuario.TipoUsuario = dto.TipoUsuario;
            }

            if (!string.IsNullOrEmpty(dto.Contraseña))
            {
                // usuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(dto.Contraseña);
                usuario.Contraseña = dto.Contraseña; // Solo desarrollo
            }

            if (!string.IsNullOrEmpty(dto.EstadoUser))
                usuario.EstadoUser = dto.EstadoUser;

            await _usuarioRepository.UpdateAsync(usuario);
        }

        public async Task ActivarDesactivarAsync(int id, bool activar)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado");

            usuario.EstadoUser = activar ? "Activo" : "Bloqueado";
            await _usuarioRepository.UpdateAsync(usuario);
        }

        public async Task CambiarContraseñaAsync(int id, string nuevaContraseña)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado");

            // usuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(nuevaContraseña);
            usuario.Contraseña = nuevaContraseña; // Solo desarrollo
            await _usuarioRepository.UpdateAsync(usuario);
        }
    }

}
