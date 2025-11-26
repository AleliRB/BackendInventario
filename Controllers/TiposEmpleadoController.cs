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
    public class TiposEmpleadoController : ControllerBase
    {
        private readonly ITiposEmpleadoRepository _tipoEmpleadoRepository;

        public TiposEmpleadoController(ITiposEmpleadoRepository tipoEmpleadoRepository)
        {
            _tipoEmpleadoRepository = tipoEmpleadoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tipos = await _tipoEmpleadoRepository.GetAllAsync();

                // Mapear a DTO para evitar ciclos
                var tiposDto = tipos.Select(t => new TipoEmpleadoConEmpleadosDto
                {
                    IdTipEmp = t.IdTipEmp,
                    Nombre = t.Nombre,
                    Empleados = t.Empleados?.Select(e => new EmpleadoSimpleDto
                    {
                        IdEmp = e.IdEmp,
                        Nombre = e.Nombre,
                        Apellido = e.Apellido,
                        Dni = e.Dni,
                        Email = e.Email
                    }).ToList()
                });

                return Ok(tiposDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener tipos de empleado", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var tipo = await _tipoEmpleadoRepository.GetByIdAsync(id);
                if (tipo == null)
                    return NotFound(new { message = "Tipo de empleado no encontrado" });

                var tipoDto = new TipoEmpleadoConEmpleadosDto
                {
                    IdTipEmp = tipo.IdTipEmp,
                    Nombre = tipo.Nombre,
                    Empleados = tipo.Empleados?.Select(e => new EmpleadoSimpleDto
                    {
                        IdEmp = e.IdEmp,
                        Nombre = e.Nombre,
                        Apellido = e.Apellido,
                        Dni = e.Dni,
                        Email = e.Email
                    }).ToList()
                };

                return Ok(tipoDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener tipo de empleado", error = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create([FromBody] TipoEmpleadoDto dto)
        {
            try
            {
                var tipo = new TiposEmpleado
                {
                    Nombre = dto.Nombre
                };

                await _tipoEmpleadoRepository.AddAsync(tipo);
                return CreatedAtAction(nameof(GetById), new { id = tipo.IdTipEmp }, tipo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear tipo de empleado", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Update(int id, [FromBody] TipoEmpleadoDto dto)
        {
            try
            {
                var tipo = await _tipoEmpleadoRepository.GetByIdAsync(id);
                if (tipo == null)
                    return NotFound(new { message = "Tipo de empleado no encontrado" });

                tipo.Nombre = dto.Nombre;
                await _tipoEmpleadoRepository.UpdateAsync(tipo);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar tipo de empleado", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (!await _tipoEmpleadoRepository.ExistsAsync(id))
                    return NotFound(new { message = "Tipo de empleado no encontrado" });

                await _tipoEmpleadoRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar tipo de empleado", error = ex.Message });
            }
        }
    }
}