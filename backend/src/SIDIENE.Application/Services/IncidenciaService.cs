using Microsoft.Extensions.Logging;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Application.Services;

public class IncidenciaService : IIncidenciaService
{
    private readonly IIncidenciaRepository _incRepo;
    private readonly IEstudianteRepository _estRepo;
    private readonly IExpedienteRepository _expRepo;
    private readonly ITutorRepository _tutorRepo;
    private readonly IMotivoIncidenciaRepository _motivoRepo;
    private readonly IFolioGenerator _folioGen;
    private readonly IEmailService _email;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<IncidenciaService> _logger;

    public IncidenciaService(
        IIncidenciaRepository incRepo,
        IEstudianteRepository estRepo,
        IExpedienteRepository expRepo,
        ITutorRepository tutorRepo,
        IMotivoIncidenciaRepository motivoRepo,
        IFolioGenerator folioGen,
        IEmailService email,
        IUnitOfWork uow,
        ILogger<IncidenciaService> logger)
    {
        _incRepo = incRepo;
        _estRepo = estRepo;
        _expRepo = expRepo;
        _tutorRepo = tutorRepo;
        _motivoRepo = motivoRepo;
        _folioGen = folioGen;
        _email = email;
        _uow = uow;
        _logger = logger;
    }

    public async Task<IncidenciaDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var inc = await _incRepo.GetByIdAsync(id, ct);
        return inc is null ? null : await ToDtoAsync(inc, ct);
    }

    public async Task<List<IncidenciaDto>> BuscarAsync(
        string? curp, string? estado, string? severidad, CancellationToken ct = default)
    {
        var lista = await _incRepo.BuscarAsync(curp, estado, severidad, ct);
        var result = new List<IncidenciaDto>(lista.Count);
        foreach (var inc in lista)
            result.Add(await ToDtoAsync(inc, ct));
        return result;
    }

    public async Task<List<IncidenciaDto>> GetByEstudianteAsync(
        string curp, CancellationToken ct = default)
    {
        var lista = await _incRepo.GetByEstudianteAsync(curp, ct);
        var result = new List<IncidenciaDto>(lista.Count);
        foreach (var inc in lista)
            result.Add(await ToDtoAsync(inc, ct));
        return result;
    }

    public async Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto dto, CancellationToken ct = default)
    {
        var estudiante = await _estRepo.GetByCurpAsync(dto.EstudianteCurp, ct)
            ?? throw new KeyNotFoundException($"Estudiante {dto.EstudianteCurp} no encontrado");

        var motivo = await _motivoRepo.GetByIdAsync(dto.MotivoId, ct)
            ?? throw new KeyNotFoundException($"Motivo {dto.MotivoId} no encontrado");

        if (!motivo.Activo)
            throw new InvalidOperationException($"El motivo '{motivo.Descripcion}' no está activo");

        // ------------------------------------------------------------
        // Generar folio: CURP4-YYMM-NNN
        // ------------------------------------------------------------
        var prefijo = dto.EstudianteCurp[..4].ToUpperInvariant();
        var yymm = $"{DateTime.UtcNow:yy}{DateTime.UtcNow:MM}";
        var folioPrefix = $"{prefijo}-{yymm}-";

        var count = await _incRepo.CountByFolioPrefixAsync(folioPrefix, ct);
        var folio = _folioGen.GenerarFolioIncidencia(dto.EstudianteCurp, count + 1);

        // ------------------------------------------------------------
        // Buscar o crear expediente
        // ------------------------------------------------------------
        var expediente = await _expRepo.GetByEstudianteAsync(dto.EstudianteCurp, ct);
        if (expediente is null)
        {
            var folioExp = _folioGen.GenerarFolioExpediente(estudiante);
            expediente = new Expediente
            {
                Folio = folioExp,
                EstudianteCurp = estudiante.Curp,
                FechaCreacion = DateTime.UtcNow,
            };
            await _expRepo.AddAsync(expediente, ct);
        }

        var incidencia = new Incidencia
        {
            Folio = folio,                                  // ← NUEVO
            EstudianteCurp = dto.EstudianteCurp,
            MotivoId = dto.MotivoId,
            Descripcion = dto.Descripcion,
            NivelSeveridad = dto.NivelSeveridad,
            Estado = "PENDIENTE",
            PersonalRegistro = dto.PersonalRegistro,
            Fecha = DateTime.UtcNow,
        };

        await _incRepo.AddAsync(incidencia, ct);
        await _uow.SaveChangesAsync(ct);

        var creada = await _incRepo.GetByIdAsync(incidencia.Id, ct);
        return await ToDtoAsync(creada!, ct);
    }

    public async Task<IncidenciaDto> ValidarAsync(int id, CancellationToken ct = default)
    {
        var incidencia = await _incRepo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Incidencia {id} no encontrada");

        if (incidencia.Estado == "VALIDADO")
            throw new InvalidOperationException("La incidencia ya está validada");

        incidencia.Estado = "VALIDADO";
        _incRepo.Update(incidencia);
        await _uow.SaveChangesAsync(ct);

        _logger.LogInformation("Incidencia {Id} validada", incidencia.Id);

        await NotificarTutoresAsync(incidencia, ct);

        var actualizada = await _incRepo.GetByIdAsync(id, ct);
        return await ToDtoAsync(actualizada!, ct);
    }

    private async Task NotificarTutoresAsync(Incidencia incidencia, CancellationToken ct)
    {
        try
        {
            var estudiante = await _estRepo.GetByCurpAsync(incidencia.EstudianteCurp, ct);
            if (estudiante is null) return;

            var expediente = await _expRepo.GetByEstudianteAsync(incidencia.EstudianteCurp, ct);
            var folio = expediente?.Folio ?? "N/A";

            var tutores = await _tutorRepo.GetByEstudianteAsync(incidencia.EstudianteCurp, ct);
            var tutoresConEmail = tutores
                .Where(t => !string.IsNullOrWhiteSpace(t.Email))
                .ToList();

            if (tutoresConEmail.Count == 0) return;

            var nombreEstudiante =
                $"{estudiante.Nombres} {estudiante.ApellidoPaterno} {estudiante.ApellidoMaterno}".Trim();

            var motivoDescripcion = incidencia.Motivo?.Descripcion ?? "Sin motivo";

            foreach (var tutor in tutoresConEmail)
            {
                try
                {
                    var nombreTutor =
                        $"{tutor.Nombres} {tutor.ApellidoPaterno} {tutor.ApellidoMaterno}".Trim();

                    await _email.NotificarIncidenciaAsync(new IncidenciaEmailDto(
                        TutorEmail: tutor.Email!,
                        TutorNombre: nombreTutor,
                        EstudianteNombre: nombreEstudiante,
                        Motivo: motivoDescripcion,
                        NivelSeveridad: incidencia.NivelSeveridad,
                        Descripcion: incidencia.Descripcion,
                        Fecha: incidencia.Fecha,
                        FolioExpediente: folio
                    ), ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error enviando correo a {Email}", tutor.Email);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en NotificarTutoresAsync {Id}", incidencia.Id);
        }
    }

    public async Task<AcuerdoDto> AgregarAcuerdoAsync(
        int incidenciaId, CrearAcuerdoDto dto, CancellationToken ct = default)
    {
        var incidencia = await _incRepo.GetByIdAsync(incidenciaId, ct)
            ?? throw new KeyNotFoundException($"Incidencia {incidenciaId} no encontrada");

        var acuerdo = new Acuerdo
        {
            Descripcion = dto.Descripcion,
            Estatus = dto.Estatus,
            FechaCreacion = DateTime.UtcNow,
            IncidenciaId = incidenciaId,
        };

        await _incRepo.AddAcuerdoAsync(acuerdo, ct);
        await _uow.SaveChangesAsync(ct);

        return new AcuerdoDto(
            acuerdo.Id, acuerdo.Descripcion, acuerdo.Estatus, acuerdo.FechaCreacion);
    }

    private async Task<IncidenciaDto> ToDtoAsync(Incidencia inc, CancellationToken ct)
    {
        var expediente = await _expRepo.GetByEstudianteAsync(inc.EstudianteCurp, ct);

        return new IncidenciaDto(
            inc.Id,
            inc.Folio,                                       // ← NUEVO
            inc.CodigoVerificacion,
            inc.EstudianteCurp,
            inc.MotivoId,
            inc.Motivo?.Descripcion ?? "Sin motivo",
            inc.Motivo?.Codigo ?? "",
            inc.Motivo?.Categoria ?? "",
            inc.Descripcion,
            inc.NivelSeveridad,
            inc.Estado,
            inc.PersonalRegistro,
            inc.Fecha,
            expediente?.Folio,
            inc.Acuerdos
                .Select(a => new AcuerdoDto(a.Id, a.Descripcion, a.Estatus, a.FechaCreacion))
                .ToList()
        );
    }

    public async Task<IncidenciaDto?> GetByFolioAsync(string folio, CancellationToken ct = default)
    {
        var inc = await _incRepo.GetByFolioAsync(folio, ct);
        return inc is null ? null : await ToDtoAsync(inc, ct);
    }

    public async Task<IncidenciaListaPdfDto> ObtenerListaParaPdfAsync(
    List<string> folios, CancellationToken ct = default)
{
    var lista = await _incRepo.BuscarAsync(null, null, null, ct);
    var filtrados = lista
        .Where(i => folios.Contains(i.Folio))
        .OrderByDescending(i => i.Fecha)
        .ToList();

    var items = filtrados.Select(i => new IncidenciaListItemDto(
        i.Folio,
        i.EstudianteCurp,
        i.Motivo?.Descripcion ?? "Sin motivo",
        i.Motivo?.Categoria ?? "—",
        i.NivelSeveridad,
        i.Estado,
        i.PersonalRegistro ?? "—",
        i.Fecha
    )).ToList();

    return new IncidenciaListaPdfDto(
        DateTime.Now,
        folios.Count > 0 ? $"{folios.Count} incidencia(s) seleccionada(s)" : null,
        items
    );
}

}