using Factory.Back.Data;
using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Factory.Back.Repositories
{
    public class TiposEmpleadoRepository : GenericRepository<TiposEmpleado>, ITiposEmpleadoRepository
    {
        public TiposEmpleadoRepository(ApplicationDbContext context) : base(context) { }

        public override async Task<IEnumerable<TiposEmpleado>> GetAllAsync()
        {
            return await _dbSet
                .Include(t => t.Empleados) 
                .ToListAsync();
        }

        public override async Task<TiposEmpleado?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(t => t.Empleados) 
                .FirstOrDefaultAsync(t => t.IdTipEmp == id);
        }
    }
    
    }
