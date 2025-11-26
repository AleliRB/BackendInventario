using Factory.Back.Data;
using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Factory.Back.Repositories
{
    public class SalidaRepository : GenericRepository<Salidas>, ISalidaRepository
    {
        public SalidaRepository(ApplicationDbContext context) : base(context) { }

        public override async Task<IEnumerable<Salidas>> GetAllAsync()
        {
            return await _dbSet
                .Include(s => s.Empleado)
                .Include(s => s.DetallesSalida)
                    .ThenInclude(d => d.productos)
                .ToListAsync();
        }

        public async Task<Salidas?> GetWithDetallesAsync(int id)
        {
            return await _dbSet
                .Include(s => s.Empleado)
                .Include(s => s.DetallesSalida)
                    .ThenInclude(d => d.productos)
                .FirstOrDefaultAsync(s => s.IdSalida == id);
        }

        public async Task<IEnumerable<Salidas>> GetByEmpleadoAsync(int idEmp)
        {
            return await _dbSet
                .Include(s => s.Empleado)
                .Include(s => s.DetallesSalida)
                    .ThenInclude(d => d.productos)
                .Where(s => s.IdEmp == idEmp)
                .ToListAsync();
        }

        public async Task<IEnumerable<Salidas>> GetByFechaRangoAsync(DateTime inicio, DateTime fin)
        {
            return await _dbSet
                .Include(s => s.Empleado)
                .Include(s => s.DetallesSalida)
                    .ThenInclude(d => d.productos)
                .Where(s => s.FechaSalida >= inicio && s.FechaSalida <= fin)
                .ToListAsync();
        }
    }
}

