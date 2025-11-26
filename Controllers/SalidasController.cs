using Factory.Back.DTOs;
using Factory.Back.Servicies.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Factory.Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SalidasController : ControllerBase
    {
        private readonly ISalidaService _salidaService;

        public SalidasController(ISalidaService salidaService)
        {
            _salidaService = salidaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var salidas = await _salidaService.GetAllAsync();
                return Ok(salidas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener salidas", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var salida = await _salidaService.GetByIdAsync(id);
                if (salida == null)
                    return NotFound(new { message = "Salida no encontrada" });

                return Ok(salida);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener salida", error = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Almacenero")]
        public async Task<IActionResult> Create([FromBody] SalidaCreateDto dto)
        {
            try
            {
                var salida = await _salidaService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = salida.IdSalida }, salida);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear salida", error = ex.Message });
            }
        }
    }
}
