using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIDIENE.Api.Extensions;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;

namespace SIDIENE.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;
    private readonly IPasswordRecoveryService _recovery;

    public AuthController(IAuthService service, IPasswordRecoveryService recovery)
    {
        _service = service;
        _recovery = recovery;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
    {
        try
        {
            var result = await _service.LoginAsync(dto, ct);
            return Ok(new { success = true, data = result });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("cambiar-password")]
    [Authorize]
    public async Task<IActionResult> CambiarPassword([FromBody] CambiarPasswordDto dto, CancellationToken ct)
    {
        try
        {
            await _service.CambiarPasswordAsync(User.GetCurp(), dto, ct);
            return Ok(new { success = true, message = "Contraseña actualizada" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { success = false, message = ex.Message });
        }
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        return Ok(new
        {
            success = true,
            data = new
            {
                curp = User.GetCurp(),
                nombre = User.GetNombre(),
                rol = User.GetRol()
            }
        });
    }

    // ─────────────────────────────────────────────
    //  RECUPERACIÓN DE CONTRASEÑA
    // ─────────────────────────────────────────────

    [HttpPost("recuperacion/solicitar")]
    [AllowAnonymous]
    public async Task<IActionResult> SolicitarRecuperacion(
        [FromBody] SolicitarRecuperacionDto dto, CancellationToken ct)
    {
        try
        {
            await _recovery.SolicitarCodigoAsync(dto, ct);
            return Ok(new
            {
                success = true,
                message = "Si el correo está registrado, recibirás un código."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("recuperacion/confirmar")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmarRecuperacion(
        [FromBody] ConfirmarRecuperacionDto dto, CancellationToken ct)
    {
        try
        {
            await _recovery.ConfirmarRecuperacionAsync(dto, ct);
            return Ok(new { success = true, message = "Contraseña actualizada correctamente." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
}