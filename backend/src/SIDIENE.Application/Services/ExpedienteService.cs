using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Application.Services;

public class ExpedienteService : IExpedienteService
{
    private readonly IExpedienteRepository _expRepo;
    private readonly IIncidenciaRepository _incRepo;

    public ExpedienteService(IExpedienteRepository expRepo, IIncidenciaRepository incRepo)
    {
        _expRepo = expRepo;
        _incRepo = incRepo;
    }

    public async Task<ExpedienteDetalleDto?> GetByFolioAsync(string folio, CancellationToken ct = default)
    {
        var exp = await _expRepo.GetByFolioAsync(folio, ct);
        if (exp is null) return null;
        return await ToDetalleAsync(exp, ct);
    }

    public async Task<ExpedienteDetalleDto?> GetByEstudianteAsync(string curp, CancellationToken ct = default)
    {
        var exp = await _expRepo.GetByEstudianteAsync(curp, ct);
        if (exp is null) return null;
        return await ToDetalleAsync(exp, ct);
    }

    public async Task<List<ExpedienteDto>> BuscarAsync(string? grado, string? grupo, CancellationToken ct = default)
    {
        var lista = await _expRepo.BuscarAsync(grado, grupo, ct);
        var result = new List<ExpedienteDto>();

        foreach (var e in lista)
        {
            var incs = await _incRepo.GetByEstudianteAsync(e.EstudianteCurp, ct);
            result.Add(new ExpedienteDto(
                e.Folio,
                e.EstudianteCurp,
                $"{e.Estudiante.Nombres} {e.Estudiante.ApellidoPaterno} {e.Estudiante.ApellidoMaterno}".Trim(),
                e.Estudiante.Grado,
                e.Estudiante.Grupo,
                e.FechaCreacion,
                incs.Count));
        }

        return result;
    }

    private async Task<ExpedienteDetalleDto> ToDetalleAsync(Domain.Entities.Expediente e, CancellationToken ct)
    {
        var incs = await _incRepo.GetByEstudianteAsync(e.EstudianteCurp, ct);

        var incidenciaDtos = incs.Select(i => new IncidenciaDto(
            i.Id,
            i.Folio,
            i.CodigoVerificacion,
            i.EstudianteCurp,
            i.MotivoId,
            i.Motivo?.Descripcion ?? "Sin motivo",
            i.Motivo?.Codigo ?? "",
            i.Motivo?.Categoria ?? "",
            i.Descripcion,
            i.NivelSeveridad,
            i.Estado,
            i.PersonalRegistro,
            i.Fecha,
            e.Folio,
            i.Acuerdos
                .Select(a => new AcuerdoDto(a.Id, a.Descripcion, a.Estatus, a.FechaCreacion))
                .ToList()
        )).ToList();

        return new ExpedienteDetalleDto(
            e.Folio,
            e.EstudianteCurp,
            $"{e.Estudiante.Nombres} {e.Estudiante.ApellidoPaterno} {e.Estudiante.ApellidoMaterno}".Trim(),
            e.Estudiante.Grado,
            e.Estudiante.Grupo,
            e.FechaCreacion,
            incidenciaDtos);
    }

    public async Task<ExpedienteListaPdfDto> ObtenerListaParaPdfAsync(
        List<string> folios, CancellationToken ct = default)
    {
        var expedientes = await _expRepo.GetByFoliosAsync(folios, ct);

        var items = new List<ExpedienteListaItemDto>();
        foreach (var e in expedientes.OrderBy(x => x.Estudiante.ApellidoPaterno)
                                      .ThenBy(x => x.Estudiante.Nombres))
        {
            var incs = await _incRepo.GetByEstudianteAsync(e.EstudianteCurp, ct);
            items.Add(new ExpedienteListaItemDto(
                e.Folio,
                e.Estudiante.Curp,
                $"{e.Estudiante.Nombres} {e.Estudiante.ApellidoPaterno} {e.Estudiante.ApellidoMaterno}".Trim(),
                e.Estudiante.Grado,
                e.Estudiante.Grupo,
                incs.Count,
                e.FechaCreacion
            ));
        }

        return new ExpedienteListaPdfDto(
            DateTime.Now,
            folios.Count > 0 ? $"{folios.Count} expediente(s) seleccionado(s)" : null,
            items
        );
    }

public async Task<ExpedientePdfDto?> ObtenerExpedientePdfAsync(
    string curp, CancellationToken ct = default)
{
    var exp = await _expRepo.GetByEstudianteAsync(curp, ct);
    if (exp is null) return null;

    var incs = await _incRepo.GetByEstudianteAsync(curp, ct);

    var estudianteDto = new EstudiantePdfDto(
        exp.Estudiante.Curp,
        $"{exp.Estudiante.Nombres} {exp.Estudiante.ApellidoPaterno} {exp.Estudiante.ApellidoMaterno}".Trim(),
        exp.Estudiante.Grado,
        exp.Estudiante.Grupo,
        Generacion: $"{exp.Estudiante.AnioInicio}-{exp.Estudiante.AnioFin}",
        Taller: exp.Estudiante.Tecnologia
    );

    var incidenciaDtos = incs.Select(i => new IncidenciaPdfItemDto(
        i.Id,
        i.Motivo?.Descripcion ?? "Sin motivo",
        i.Descripcion,
        i.NivelSeveridad,
        i.Estado,
        i.Fecha,
        i.PersonalRegistro,
        i.Acuerdos.Select(a => new AcuerdoPdfDto(
            a.Id, a.Descripcion, a.Estatus, a.FechaCreacion)).ToList()
    )).ToList();

    return new ExpedientePdfDto(
        exp.Folio,
        exp.CodigoVerificacion,
        exp.FechaCreacion,
        estudianteDto,
        incidenciaDtos
    );
}

public async Task<ExpedientePdfDto?> ObtenerExpedientePdfPorFolioAsync(
    string folio, CancellationToken ct = default)
{
    var exp = await _expRepo.GetByFolioAsync(folio, ct);
    if (exp is null) return null;

    var incs = await _incRepo.GetByEstudianteAsync(exp.EstudianteCurp, ct);

    var estudianteDto = new EstudiantePdfDto(
        exp.Estudiante.Curp,
        $"{exp.Estudiante.Nombres} {exp.Estudiante.ApellidoPaterno} {exp.Estudiante.ApellidoMaterno}".Trim(),
        exp.Estudiante.Grado,
        exp.Estudiante.Grupo,
        Generacion: $"{exp.Estudiante.AnioInicio}-{exp.Estudiante.AnioFin}",
        Taller: exp.Estudiante.Tecnologia
    );

    var incidenciaDtos = incs.Select(i => new IncidenciaPdfItemDto(
        i.Id,
        i.Motivo?.Descripcion ?? "Sin motivo",
        i.Descripcion,
        i.NivelSeveridad,
        i.Estado,
        i.Fecha,
        i.PersonalRegistro,
        i.Acuerdos.Select(a => new AcuerdoPdfDto(
            a.Id, a.Descripcion, a.Estatus, a.FechaCreacion)).ToList()
    )).ToList();

    return new ExpedientePdfDto(
        exp.Folio,
        exp.CodigoVerificacion,
        exp.FechaCreacion,
        estudianteDto,
        incidenciaDtos
    );
}

}