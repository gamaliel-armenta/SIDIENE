using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Application.Services;

public class EstudianteService : IEstudianteService
{
    private static readonly string[] EstadosValidos = { "ACTIVO", "EGRESADO", "BAJA_ADMINISTRATIVA" };

    private readonly IEstudianteRepository _repo;
    private readonly IUnitOfWork _uow;

    public EstudianteService(IEstudianteRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<List<EstudianteDto>> BuscarAsync(string? grado, string? grupo, string? q, CancellationToken ct = default)
    {
        var lista = await _repo.BuscarAsync(grado, grupo, q, ct);
        return lista.Select(ToDto).ToList();
    }

    public async Task<EstudianteDto?> GetByCurpAsync(string curp, CancellationToken ct = default)
    {
        var e = await _repo.GetByCurpAsync(curp, ct);
        return e is null ? null : ToDto(e);
    }

    public async Task<EstudianteDto> CrearAsync(CrearEstudianteDto dto, CancellationToken ct = default)
    {
        var curp = dto.Curp.ToUpperInvariant();

        if (await _repo.ExisteAsync(curp, ct))
            throw new InvalidOperationException($"Ya existe un estudiante con CURP {curp}");

        var estudiante = new Estudiante
        {
            Curp = curp,
            Nombres = dto.Nombres,
            ApellidoPaterno = dto.ApellidoPaterno,
            ApellidoMaterno = dto.ApellidoMaterno,
            Grado = dto.Grado,
            Grupo = dto.Grupo,
            AnioInicio = dto.AnioInicio,
            AnioFin = dto.AnioFin,
            Tecnologia = dto.Tecnologia,
            Estado = "ACTIVO",
            FechaIngreso = DateTime.UtcNow,
        };

        await _repo.AddAsync(estudiante, ct);
        await _uow.SaveChangesAsync(ct);

        return ToDto(estudiante);
    }

    public async Task<EstudianteDto> ActualizarAsync(string curp, ActualizarEstudianteDto dto, CancellationToken ct = default)
    {
        var estudiante = await _repo.GetByCurpAsync(curp.ToUpperInvariant(), ct)
            ?? throw new KeyNotFoundException($"Estudiante {curp} no encontrado");

        if (!EstadosValidos.Contains(dto.Estado))
            throw new InvalidOperationException(
                $"Estado '{dto.Estado}' no válido. Válidos: {string.Join(", ", EstadosValidos)}");

        estudiante.Nombres = dto.Nombres;
        estudiante.ApellidoPaterno = dto.ApellidoPaterno;
        estudiante.ApellidoMaterno = dto.ApellidoMaterno;
        estudiante.Grado = dto.Grado;
        estudiante.Grupo = dto.Grupo;
        estudiante.Tecnologia = dto.Tecnologia;
        estudiante.Estado = dto.Estado;

        _repo.Update(estudiante);
        await _uow.SaveChangesAsync(ct);

        return ToDto(estudiante);
    }

    public async Task<EstudianteDto> CambiarEstadoAsync(string curp, string nuevoEstado, CancellationToken ct = default)
    {
        if (!EstadosValidos.Contains(nuevoEstado))
            throw new InvalidOperationException(
                $"Estado '{nuevoEstado}' no válido. Válidos: {string.Join(", ", EstadosValidos)}");

        var estudiante = await _repo.GetByCurpAsync(curp.ToUpperInvariant(), ct)
            ?? throw new KeyNotFoundException($"Estudiante {curp} no encontrado");

        estudiante.Estado = nuevoEstado;
        _repo.Update(estudiante);
        await _uow.SaveChangesAsync(ct);

        return ToDto(estudiante);
    }

    public async Task DeleteAsync(string curp, CancellationToken ct = default)
    {
        var estudiante = await _repo.GetByCurpAsync(curp.ToUpperInvariant(), ct)
            ?? throw new KeyNotFoundException($"Estudiante {curp} no encontrado");

        _repo.Delete(estudiante);
        await _uow.SaveChangesAsync(ct);
    }

    private static EstudianteDto ToDto(Estudiante e) => new(
        e.Curp, e.Nombres, e.ApellidoPaterno, e.ApellidoMaterno,
        e.Grado, e.Grupo, e.Estado, e.AnioInicio, e.AnioFin, e.Tecnologia, e.FechaIngreso);

        public async Task<EstudianteListaPdfDto> ObtenerListaParaPdfAsync(
    List<string> curps, CancellationToken ct = default)
{
    var lista = await _repo.BuscarAsync(null, null, null, ct);
    var filtrados = lista
        .Where(e => curps.Contains(e.Curp))
        .OrderBy(e => e.ApellidoPaterno)
        .ThenBy(e => e.Nombres)
        .ToList();

    var items = filtrados.Select(e => new EstudianteListItemDto(
        e.Curp,
        $"{e.Nombres} {e.ApellidoPaterno} {e.ApellidoMaterno}".Trim(),
        e.Grado,
        e.Grupo,
        e.Estado,
        e.Tecnologia,
        e.FechaIngreso
    )).ToList();

    return new EstudianteListaPdfDto(
        DateTime.Now,
        curps.Count > 0 ? $"{curps.Count} estudiante(s) seleccionado(s)" : null,
        items
    );
}
}