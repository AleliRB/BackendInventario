using Factory.Back.Data;
using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Factory.Back.Repositories
{
    public class EmpleadoRepository : GenericRepository<Empleado>, IEmpleadoRepository
    {
        public EmpleadoRepository(ApplicationDbContext context) : base(context) { }

        public override async Task<IEnumerable<Empleado>> GetAllAsync()
        {
            return await _dbSet
                .Include(e => e.TipoEmpleado)
                .ToListAsync();
        }

        public override async Task<Empleado?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(e => e.TipoEmpleado)
                .FirstOrDefaultAsync(e => e.IdEmp == id);
        }
    }
}
