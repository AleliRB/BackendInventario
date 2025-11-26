using Factory.Back.Entidades;

namespace Factory.Back.Repositories.Interfaces
{
    public interface IProductoRepository : IGenericRepository<Productos>
    {
        Task<IEnumerable<Productos>> GetByCategoriaAsync(int idCategoria);
        Task<IEnumerable<Productos>> GetByProveedorAsync(int idProveedor);
        Task ActualizarStockAsync(int idProd, int cantidad);
    }
}
