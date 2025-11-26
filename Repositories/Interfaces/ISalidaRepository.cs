using Factory.Back.Entidades;

namespace Factory.Back.Repositories.Interfaces
{
    public interface ISalidaRepository : IGenericRepository<Salidas>
    {
        Task<Salidas?> GetWithDetallesAsync(int id);
        Task<IEnumerable<Salidas>> GetByEmpleadoAsync(int idEmp);
        Task<IEnumerable<Salidas>> GetByFechaRangoAsync(DateTime inicio, DateTime fin);
    }
}
