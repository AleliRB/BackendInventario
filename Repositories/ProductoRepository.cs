using Factory.Back.Data;
using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Factory.Back.Repositories
{
    public class ProductoRepository : GenericRepository<Productos>, IProductoRepository
    {
        public ProductoRepository(ApplicationDbContext context) : base(context) { }

        public override async Task<IEnumerable<Productos>> GetAllAsync()
        {
            return await _dbSet
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .ToListAsync();
        }

        public async Task<IEnumerable<Productos>> GetByCategoriaAsync(int idCategoria)
        {
            return await _dbSet
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Where(p => p.IdCategoria == idCategoria)
                .ToListAsync();
        }

        public async Task<IEnumerable<Productos>> GetByProveedorAsync(int idProveedor)
        {
            return await _dbSet
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Where(p => p.IdProveedor == idProveedor)
                .ToListAsync();
        }

        public async Task ActualizarStockAsync(int idProd, int cantidad)
        {
            var producto = await _dbSet.FindAsync(idProd);
            if (producto != null)
            {
                producto.StockActual += cantidad;
                await _context.SaveChangesAsync();
            }
        }
    }
}
