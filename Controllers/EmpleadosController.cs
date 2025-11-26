using Factory.Back.DTOs;

using Factory.Back.Entidades;
using Factory.Back.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Factory.Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmpleadosController : ControllerBase
    {
        private readonly IGenericRepository<Empleado> _empleadoRepository;
        private readonly IGenericRepository<TipoEmpleado> _tipoEmpleadoRepository;

        public EmpleadosController(
            IGenericRepository<Empleado> empleadoRepository,
            IGenericRepository<TipoEmpleado> tipoEmpleadoRepository)
        {
            _empleadoRepository = empleadoRepository;
            _tipoEmpleadoRepository = tipoEmpleadoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var empleados = await _empleadoRepository.GetAllAsync();
                var empleadosDto = empleados.Select(e => new EmpleadoDto
                {
                    IdEmp = e.IdEmp,
                    Nombre = e.Nombre,
                    Apellido = e.Apellido,
                    Dni = e.Dni,
                    Telefono = e.Telefono,
                    Email = e.Email,
                    Direccion = e.Direccion,
                    TipoEmpleado = e.TipoEmpleado?.Nombre
                });

                return Ok(empleadosDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener empleados", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var empleado = await _empleadoRepository.GetByIdAsync(id);
                if (empleado == null)
                    return NotFound(new { message = "Empleado no encontrado" });

                var empleadoDto = new EmpleadoDto
                {
                    IdEmp = empleado.IdEmp,
                    Nombre = empleado.Nombre,
                    Apellido = empleado.Apellido,
                    Dni = empleado.Dni,
                    Telefono = empleado.Telefono,
                    Email = empleado.Email,
                    Direccion = empleado.Direccion,
                    TipoEmpleado = empleado.TipoEmpleado?.Nombre
                };

                return Ok(empleadoDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener empleado", error = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create([FromBody] EmpleadoCreateDto dto)
        {
            try
            {
                // Validar que el tipo de empleado exista
                if (!await _tipoEmpleadoRepository.ExistsAsync(dto.IdTipEmp))
                    return BadRequest(new { message = "El tipo de empleado no existe" });

                var empleado = new Empleado
                {
                    Nombre = dto.Nombre,
                    Apellido = dto.Apellido,
                    Dni = dto.Dni,
                    Telefono = dto.Telefono,
                    Email = dto.Email,
                    Direccion = dto.Direccion,
                    IdTipEmp = dto.IdTipEmp
                };

                await _empleadoRepository.AddAsync(empleado);

                var empleadoDto = new EmpleadoDto
                {
                    IdEmp = empleado.IdEmp,
                    Nombre = empleado.Nombre,
                    Apellido = empleado.Apellido,
                    Dni = empleado.Dni,
                    Telefono = empleado.Telefono,
                    Email = empleado.Email,
                    Direccion = empleado.Direccion
                };

                return CreatedAtAction(nameof(GetById), new { id = empleado.IdEmp }, empleadoDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear empleado", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Update(int id, [FromBody] EmpleadoCreateDto dto)
        {
            try
            {
                var empleado = await _empleadoRepository.GetByIdAsync(id);
                if (empleado == null)
                    return NotFound(new { message = "Empleado no encontrado" });

                if (!await _tipoEmpleadoRepository.ExistsAsync(dto.IdTipEmp))
                    return BadRequest(new { message = "El tipo de empleado no existe" });

                empleado.Nombre = dto.Nombre;
                empleado.Apellido = dto.Apellido;
                empleado.Dni = dto.Dni;
                empleado.Telefono = dto.Telefono;
                empleado.Email = dto.Email;
                empleado.Direccion = dto.Direccion;
                empleado.IdTipEmp = dto.IdTipEmp;

                await _empleadoRepository.UpdateAsync(empleado);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar empleado", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (!await _empleadoRepository.ExistsAsync(id))
                    return NotFound(new { message = "Empleado no encontrado" });

                await _empleadoRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar empleado", error = ex.Message });
            }
        }
    }
}
