using Factory.Back.DTOs;
using Factory.Back.Entidades;
using Factory.Back.Migrations;
using Factory.Back.Repositories.Interfaces;
using Factory.Back.Servicies.Interfaces;
using DetalleSalida = Factory.Back.Entidades.DetalleSalida;

namespace Factory.Back.Servicies
{
    public class SalidaService : ISalidaService
    {
        private readonly ISalidaRepository _salidaRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly IGenericRepository<DetalleSalida> _detalleSalidaRepository;

        public SalidaService(
            ISalidaRepository salidaRepository,
            IProductoRepository productoRepository,
            IGenericRepository<DetalleSalida> detalleSalidaRepository)
        {
            _salidaRepository = salidaRepository;
            _productoRepository = productoRepository;
            _detalleSalidaRepository = detalleSalidaRepository;
        }

        public async Task<IEnumerable<SalidaDto>> GetAllAsync()
        {
            var salidas = await _salidaRepository.GetAllAsync();
            return salidas.Select(s => new SalidaDto
            {
                IdSalida = s.IdSalida,
                DestinoSalida = s.DestinoSalida,
                FechaSalida = s.FechaSalida,
                FechaDevolucion = s.FechaDevolucion,
                Empleado = s.Empleado != null ? $"{s.Empleado.Nombre} {s.Empleado.Apellido}" : null,
                Detalles = s.DetallesSalida?.Select(d => new DetalleSalidaDto
                {
                    Producto = d.productos?.Nombre,
                    StockSalida = d.StockSalida
                }).ToList()
            });
        }

        public async Task<SalidaDto?> GetByIdAsync(int id)
        {
            var salida = await _salidaRepository.GetWithDetallesAsync(id);
            if (salida == null) return null;

            return new SalidaDto
            {
                IdSalida = salida.IdSalida,
                DestinoSalida = salida.DestinoSalida,
                FechaSalida = salida.FechaSalida,
                FechaDevolucion = salida.FechaDevolucion,
                Empleado = salida.Empleado != null ? $"{salida.Empleado.Nombre} {salida.Empleado.Apellido}" : null,
                Detalles = salida.DetallesSalida?.Select(d => new DetalleSalidaDto
                {
                    Producto = d.productos?.Nombre,
                    StockSalida = d.StockSalida
                }).ToList()
            };
        }

        public async Task<SalidaDto> CreateAsync(SalidaCreateDto dto)
        {
            // Validar que todos los productos existan y tengan suficiente stock
            foreach (var detalle in dto.Detalles)
            {
                var producto = await _productoRepository.GetByIdAsync(detalle.CodProducto);
                if (producto == null)
                    throw new InvalidOperationException($"El producto con ID {detalle.CodProducto} no existe");

                if (producto.StockActual < detalle.StockSalida)
                    throw new InvalidOperationException($"Stock insuficiente para el producto {producto.Nombre}");
            }

            var salida = new Salidas
            {
                DestinoSalida = dto.DestinoSalida,
                FechaSalida = dto.FechaSalida,
                GeneradorSalida = dto.IdEmp,
                IdEmp = dto.IdEmp
            };

            await _salidaRepository.AddAsync(salida);

            // Crear detalles y actualizar stock
            foreach (var detalleDto in dto.Detalles)
            {
                var detalle = new DetalleSalida
                {
                    IdSalida = salida.IdSalida,
                    CodProducto = detalleDto.CodProducto,
                    StockSalida = detalleDto.StockSalida
                };

                await _detalleSalidaRepository.AddAsync(detalle);
                await _productoRepository.ActualizarStockAsync(detalleDto.CodProducto, -detalleDto.StockSalida);
            }

            return new SalidaDto
            {
                IdSalida = salida.IdSalida,
                DestinoSalida = salida.DestinoSalida,
                FechaSalida = salida.FechaSalida
            };
        }
    }
}
