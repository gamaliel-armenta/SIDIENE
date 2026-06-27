using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SidieneApi.DTOs;
using SidieneApi.Services;

namespace SidieneApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _staffService;
        public StaffController(IStaffService staffService) => _staffService = staffService;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? searchQuery, [FromQuery] string? rol)
        {
            var staff = await _staffService.GetAllAsync(searchQuery, rol);
            return Ok(new { success = true, data = staff, count = staff.Count() });
        }

        [HttpGet("{curp}")]
        public async Task<IActionResult> GetByCurp(string curp)
        {
            var staff = await _staffService.GetByCurpAsync(curp);
            if (staff == null) return NotFound(new { success = false, message = "Personal no encontrado" });
            return Ok(new { success = true, data = staff });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StaffCreateDto dto)
        {
            try
            {
                var staff = await _staffService.CreateAsync(dto);
                return Ok(new { success = true, message = "Personal registrado exitosamente", data = new { curp = staff.Curp } });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{curp}")]
        public async Task<IActionResult> Update(string curp, [FromBody] StaffUpdateDto dto)
        {
            try
            {
                var staff = await _staffService.UpdateAsync(curp, dto);
                return Ok(new { success = true, message = "Personal actualizado", data = staff });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { success = false, message = "Personal no encontrado" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{curp}")]
        public async Task<IActionResult> Delete(string curp)
        {
            try
            {
                await _staffService.DeleteAsync(curp);
                return Ok(new { success = true, message = "Personal eliminado" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { success = false, message = "Personal no encontrado" });
            }
        }
    }
}