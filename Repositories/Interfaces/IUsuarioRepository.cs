using Factory.Back.Entidades;

namespace Factory.Back.Repositories.Interfaces
{

    public interface IUsuarioRepository : IGenericRepository<Usuario>
    {
        Task<Usuario?> GetByNombreAsync(string nombre);
        Task<IEnumerable<Usuario>> GetByEstadoAsync(string estado);
        Task<bool> NombreExistsAsync(string nombre, int? excludeId = null);
    }
}
