using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Application.Services;

public class VerificacionService : IVerificacionService
{
    private readonly IIncidenciaRepository _incRepo;
    private readonly ICanalizacionRepository _canRepo;
    private readonly IExpedienteRepository _expRepo;

    public VerificacionService(
        IIncidenciaRepository incRepo,
        ICanalizacionRepository canRepo,
        IExpedienteRepository expRepo)
    {
        _incRepo = incRepo;
        _canRepo = canRepo;
        _expRepo = expRepo;
    }

    public async Task<VerificacionResultDto?> VerificarAsync(string codigo, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(codigo)) return null;
        codigo = codigo.Trim().ToLowerInvariant();

        var inc = await _incRepo.GetByCodigoVerificacionAsync(codigo, ct);
        if (inc is not null)
        {
            return new VerificacionResultDto(
                codigo,
                "INCIDENCIA",
                inc.Folio,
                inc.Fecha,
                inc.Estado,
                OfuscarNombre(inc.EstudianteCurp),
                OfuscarCurp(inc.EstudianteCurp));
        }

        var can = await _canRepo.GetByCodigoVerificacionAsync(codigo, ct);
        if (can is not null)
        {
            return new VerificacionResultDto(
                codigo,
                "CANALIZACION",
                can.Folio,
                can.FechaCreacion,
                can.Estado,
                OfuscarNombre(can.EstudianteCurp),
                OfuscarCurp(can.EstudianteCurp));
        }

        var exp = await _expRepo.GetByCodigoVerificacionAsync(codigo, ct);
        if (exp is not null)
        {
            return new VerificacionResultDto(
                codigo,
                "EXPEDIENTE",
                exp.Folio,
                exp.FechaCreacion,
                "ACTIVO",
                OfuscarNombre(exp.EstudianteCurp),
                OfuscarCurp(exp.EstudianteCurp));
        }

        return null;
    }

    // Ofusca: A*** B*** C***  → mostramos solo la inicial de cada palabra del CURP (no tenemos nombres aquí)
    private static string OfuscarNombre(string? curp) => "—";

    private static string OfuscarCurp(string? curp)
    {
        if (string.IsNullOrWhiteSpace(curp) || curp.Length < 10) return "—";
        return $"{curp[..4]}****{curp[^2..]}";
    }
}