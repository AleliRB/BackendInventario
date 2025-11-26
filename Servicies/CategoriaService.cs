using Factory.Back.DTOs;
using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Factory.Back.Servicies.Interfaces;

namespace Factory.Back.Servicies
{
    public class CategoriaService : ICategoriaService
    {
        private readonly IGenericRepository<Categoria> _categoriaRepository;

        public CategoriaService(IGenericRepository<Categoria> categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
        {
            var categorias = await _categoriaRepository.GetAllAsync();
            return categorias.Select(c => new CategoriaDto
            {
                IdCat = c.IdCat,
                Descripcion = c.Descripcion
            });
        }

        public async Task<CategoriaDto?> GetByIdAsync(int id)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(id);
            if (categoria == null) return null;

            return new CategoriaDto
            {
                IdCat = categoria.IdCat,
                Descripcion = categoria.Descripcion
            };
        }

        public async Task<CategoriaDto> CreateAsync(CategoriaCreateDto dto)
        {
            var categoria = new Categoria
            {
                Descripcion = dto.Descripcion
            };

            await _categoriaRepository.AddAsync(categoria);

            return new CategoriaDto
            {
                IdCat = categoria.IdCat,
                Descripcion = categoria.Descripcion
            };
        }

        public async Task UpdateAsync(int id, CategoriaCreateDto dto)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(id);
            if (categoria == null)
                throw new InvalidOperationException("Categoría no encontrada");

            categoria.Descripcion = dto.Descripcion;
            await _categoriaRepository.UpdateAsync(categoria);
        }

        public async Task DeleteAsync(int id)
        {
            if (!await _categoriaRepository.ExistsAsync(id))
                throw new InvalidOperationException("Categoría no encontrada");

            await _categoriaRepository.DeleteAsync(id);
        }
    }

}
