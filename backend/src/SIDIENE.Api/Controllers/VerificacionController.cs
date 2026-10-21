using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIDIENE.Application.Interfaces;

namespace SIDIENE.Api.Controllers;

[ApiController]
[Route("api/verificacion")]
[AllowAnonymous]
public class VerificacionController : ControllerBase
{
    private readonly IVerificacionService _service;

    public VerificacionController(IVerificacionService service) => _service = service;

    [HttpGet("{codigo}")]
    public async Task<IActionResult> Verificar(string codigo, CancellationToken ct)
    {
        var result = await _service.VerificarAsync(codigo, ct);
        if (result is null)
            return NotFound(new { success = false, message = "Código no válido o documento no encontrado" });

        return Ok(new { success = true, data = result });
    }
}