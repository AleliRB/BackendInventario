using Factory.Back.DTOs;
using Factory.Back.Servicies.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Factory.Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProveedoresController : ControllerBase
    {
        private readonly IProveedorService _proveedorService;

        public ProveedoresController(IProveedorService proveedorService)
        {
            _proveedorService = proveedorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var proveedores = await _proveedorService.GetAllAsync();
                return Ok(proveedores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener proveedores", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var proveedor = await _proveedorService.GetByIdAsync(id);
                if (proveedor == null)
                    return NotFound(new { message = "Proveedor no encontrado" });

                return Ok(proveedor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener proveedor", error = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Almacenero")]
        public async Task<IActionResult> Create([FromBody] ProveedorCreateDto dto)
        {
            try
            {
                var proveedor = await _proveedorService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = proveedor.Id }, proveedor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear proveedor", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Almacenero")]
        public async Task<IActionResult> Update(int id, [FromBody] ProveedorUpdateDto dto)
        {
            try
            {
                await _proveedorService.UpdateAsync(id, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar proveedor", error = ex.Message });
            }
        }

        [HttpPatch("{id}/bloquear")]
        [Authorize(Roles = "Administrador,Almacenero")]
        public async Task<IActionResult> Bloquear(int id)
        {
            try
            {
                await _proveedorService.BloquearDesbloquearAsync(id, true);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al bloquear proveedor", error = ex.Message });
            }
        }

        [HttpPatch("{id}/desbloquear")]
        [Authorize(Roles = "Administrador,Almacenero")]
        public async Task<IActionResult> Desbloquear(int id)
        {
            try
            {
                await _proveedorService.BloquearDesbloquearAsync(id, false);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al desbloquear proveedor", error = ex.Message });
            }
        }
    }
}
