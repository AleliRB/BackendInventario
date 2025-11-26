using Factory.Back.DTOs;
using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Factory.Back.Servicies.Interfaces;

namespace Factory.Back.Servicies
{
    public class ProveedorService : IProveedorService
    {
        private readonly IGenericRepository<Proveedor> _proveedorRepository;

        public ProveedorService(IGenericRepository<Proveedor> proveedorRepository)
        {
            _proveedorRepository = proveedorRepository;
        }

        public async Task<IEnumerable<ProveedorDto>> GetAllAsync()
        {
            var proveedores = await _proveedorRepository.GetAllAsync();
            return proveedores.Select(p => new ProveedorDto
            {
                Id = p.Id,
                RazonSocial = p.RazonSocial,
                Direccion = p.Direccion,
                Telefono = p.Telefono,
                Email = p.Email,
                Estado = p.Estado
            });
        }

        public async Task<ProveedorDto?> GetByIdAsync(int id)
        {
            var proveedor = await _proveedorRepository.GetByIdAsync(id);
            if (proveedor == null) return null;

            return new ProveedorDto
            {
                Id = proveedor.Id,
                RazonSocial = proveedor.RazonSocial,
                Direccion = proveedor.Direccion,
                Telefono = proveedor.Telefono,
                Email = proveedor.Email,
                Estado = proveedor.Estado
            };
        }

        public async Task<ProveedorDto> CreateAsync(ProveedorCreateDto dto)
        {
            var proveedor = new Proveedor
            {
                RazonSocial = dto.RazonSocial,
                Direccion = dto.Direccion,
                Telefono = dto.Telefono,
                Email = dto.Email,
                Estado = "Activo"
            };

            await _proveedorRepository.AddAsync(proveedor);

            return new ProveedorDto
            {
                Id = proveedor.Id,
                RazonSocial = proveedor.RazonSocial,
                Direccion = proveedor.Direccion,
                Telefono = proveedor.Telefono,
                Email = proveedor.Email,
                Estado = proveedor.Estado
            };
        }

        public async Task UpdateAsync(int id, ProveedorUpdateDto dto)
        {
            var proveedor = await _proveedorRepository.GetByIdAsync(id);
            if (proveedor == null)
                throw new InvalidOperationException("Proveedor no encontrado");

            if (!string.IsNullOrEmpty(dto.RazonSocial))
                proveedor.RazonSocial = dto.RazonSocial;

            if (!string.IsNullOrEmpty(dto.Direccion))
                proveedor.Direccion = dto.Direccion;

            if (!string.IsNullOrEmpty(dto.Telefono))
                proveedor.Telefono = dto.Telefono;

            if (!string.IsNullOrEmpty(dto.Email))
                proveedor.Email = dto.Email;

            if (!string.IsNullOrEmpty(dto.Estado))
                proveedor.Estado = dto.Estado;

            await _proveedorRepository.UpdateAsync(proveedor);
        }

        public async Task BloquearDesbloquearAsync(int id, bool bloquear)
        {
            var proveedor = await _proveedorRepository.GetByIdAsync(id);
            if (proveedor == null)
                throw new InvalidOperationException("Proveedor no encontrado");

            proveedor.Estado = bloquear ? "Bloqueado" : "Activo";
            await _proveedorRepository.UpdateAsync(proveedor);
        }
    }

}
