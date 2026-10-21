using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Application.Services;

public class TutorService : ITutorService
{
    private readonly ITutorRepository _repo;
    private readonly IUnitOfWork _uow;

    public TutorService(ITutorRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<List<TutorDto>> BuscarAsync(string? q, CancellationToken ct = default)
    {
        var lista = await _repo.BuscarAsync(q, ct);
        var result = new List<TutorDto>();
        foreach (var t in lista)
            result.Add(await ToDtoAsync(t, ct));
        return result;
    }

    public async Task<TutorDto?> GetByCurpAsync(string curp, CancellationToken ct = default)
    {
        var t = await _repo.GetByCurpAsync(curp, ct);
        return t is null ? null : await ToDtoAsync(t, ct);
    }

    public async Task<List<TutorDto>> GetByEstudianteAsync(string estudianteCurp, CancellationToken ct = default)
    {
        var lista = await _repo.GetByEstudianteAsync(estudianteCurp, ct);
        var result = new List<TutorDto>();
        foreach (var t in lista)
            result.Add(await ToDtoAsync(t, ct));
        return result;
    }

    public async Task<List<ParentescoDto>> GetParentescosAsync(CancellationToken ct = default)
    {
        var lista = await _repo.GetParentescosAsync(ct);
        return lista.Select(p => new ParentescoDto(p.Id, p.Tipo)).ToList();
    }

    public async Task<TutorDto> CrearAsync(CrearTutorDto dto, CancellationToken ct = default)
    {
        if (await _repo.ExisteAsync(dto.Curp, ct))
            throw new InvalidOperationException($"Ya existe un tutor con CURP {dto.Curp}");

        var tutor = new Tutor
        {
            Curp = dto.Curp.ToUpperInvariant(),
            Nombres = dto.Nombres,
            ApellidoPaterno = dto.ApellidoPaterno,
            ApellidoMaterno = dto.ApellidoMaterno,
            Telefono = dto.Telefono,
            Email = dto.Email?.ToLowerInvariant(),
            ParentescoId = dto.ParentescoId,
        };

        await _repo.AddAsync(tutor, ct);

        foreach (var estCurp in dto.Estudiantes)
        {
            await _repo.AddRelacionAsync(new TutorEstudiante
            {
                TutorCurp = tutor.Curp,
                EstudianteCurp = estCurp,
            }, ct);
        }

        await _uow.SaveChangesAsync(ct);

        // Recargar con navegación
        var creado = await _repo.GetByCurpAsync(tutor.Curp, ct);
        return await ToDtoAsync(creado!, ct);
    }

    public async Task<TutorDto> ActualizarAsync(string curp, ActualizarTutorDto dto, CancellationToken ct = default)
    {
        var tutor = await _repo.GetByCurpAsync(curp, ct)
            ?? throw new KeyNotFoundException($"Tutor {curp} no encontrado");

        tutor.Nombres = dto.Nombres;
        tutor.ApellidoPaterno = dto.ApellidoPaterno;
        tutor.ApellidoMaterno = dto.ApellidoMaterno;
        tutor.Telefono = dto.Telefono;
        tutor.Email = dto.Email?.ToLowerInvariant();
        tutor.ParentescoId = dto.ParentescoId;

        _repo.Update(tutor);

        // Reemplazar relaciones
        _repo.RemoveRelaciones(curp);
        foreach (var estCurp in dto.Estudiantes)
        {
            await _repo.AddRelacionAsync(new TutorEstudiante
            {
                TutorCurp = curp,
                EstudianteCurp = estCurp,
            }, ct);
        }

        await _uow.SaveChangesAsync(ct);

        var actualizado = await _repo.GetByCurpAsync(curp, ct);
        return await ToDtoAsync(actualizado!, ct);
    }

    private async Task<TutorDto> ToDtoAsync(Tutor t, CancellationToken ct)
    {
        var estudiantes = await _repo.GetEstudiantesAsociadosAsync(t.Curp, ct);
        return new TutorDto(
            t.Curp, t.Nombres, t.ApellidoPaterno, t.ApellidoMaterno,
            t.Telefono, t.Email, t.ParentescoId,
            t.Parentesco?.Tipo ?? string.Empty,
            estudiantes);
    }

    public async Task<TutorListaPdfDto> ObtenerListaParaPdfAsync(
    List<string> curps, CancellationToken ct = default)
{
    var lista = await _repo.BuscarAsync(null, ct);
    var filtrados = lista
        .Where(t => curps.Contains(t.Curp))
        .OrderBy(t => t.ApellidoPaterno)
        .ThenBy(t => t.Nombres)
        .ToList();

    var items = new List<TutorPdfDto>();
    foreach (var t in filtrados)
    {
        var ests = await _repo.GetByEstudianteAsync(t.Curp, ct);
        // Ajusta esto según cómo tengas el mapeo de estudiantes por tutor
        items.Add(new TutorPdfDto(
            t.Curp,
            $"{t.Nombres} {t.ApellidoPaterno} {t.ApellidoMaterno}".Trim(),
            t.Parentesco?.Tipo ?? "—",
            t.Telefono ?? "—",
            t.Email,
            new List<EstudiantePdfDto>() // Ajusta si quieres detalle
        ));
    }

    return new TutorListaPdfDto(DateTime.Now, items);
}
}