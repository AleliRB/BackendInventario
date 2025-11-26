using Factory.Back.Data;
using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Factory.Back.Repositories
{
    public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Usuario?> GetByNombreAsync(string nombre)
        {
            return await _dbSet
                .Include(u => u.Empleado)
                .FirstOrDefaultAsync(u => u.Nombre == nombre);
        }

        public async Task<IEnumerable<Usuario>> GetByEstadoAsync(string estado)
        {
            return await _dbSet
                .Include(u => u.Empleado)
                .Where(u => u.EstadoUser == estado)
                .ToListAsync();
        }

        public async Task<bool> NombreExistsAsync(string nombre, int? excludeId = null)
        {
            return await _dbSet.AnyAsync(u => u.Nombre == nombre && (excludeId == null || u.IdUser != excludeId));
        }

        public override async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _dbSet
                .Include(u => u.Empleado)
                    .ThenInclude(e => e.TipoEmpleado)
                .ToListAsync();
        }
    }
}
