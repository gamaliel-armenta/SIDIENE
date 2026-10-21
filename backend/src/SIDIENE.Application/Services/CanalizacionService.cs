using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Application.Services;

public class CanalizacionService : ICanalizacionService
{
    private readonly ICanalizacionRepository _repo;
    private readonly IEstudianteRepository _estRepo;
    private readonly IUnitOfWork _uow;

    private static readonly string[] EstadosValidos =
    {
        "REGISTRADA", "ASIGNADA",
        "ACUERDOS_ESTABLECIDOS", "ACUERDOS_CUMPLIDOS",
        "COMPLETADA", "CANCELADA"
    };

    public CanalizacionService(ICanalizacionRepository repo, IEstudianteRepository estRepo, IUnitOfWork uow)
    {
        _repo = repo;
        _estRepo = estRepo;
        _uow = uow;
    }

    public async Task<CanalizacionDto?> GetByFolioAsync(string folio, CancellationToken ct = default)
    {
        var c = await _repo.GetByFolioAsync(folio, ct);
        return c is null ? null : ToDto(c);
    }

    public async Task<List<CanalizacionDto>> BuscarAsync(string? grado, string? grupo, string? estado, CancellationToken ct = default)
    {
        var lista = await _repo.BuscarAsync(grado, grupo, estado, ct);
        return lista.Select(ToDto).ToList();
    }

    public async Task<List<CanalizacionDto>> GetByEstudianteAsync(string curp, CancellationToken ct = default)
    {
        var lista = await _repo.GetByEstudianteAsync(curp, ct);
        return lista.Select(ToDto).ToList();
    }

    public async Task<CanalizacionDto> CrearAsync(CrearCanalizacionDto dto, CancellationToken ct = default)
    {
        var estudiante = await _estRepo.GetByCurpAsync(dto.EstudianteCurp, ct)
            ?? throw new KeyNotFoundException($"Estudiante {dto.EstudianteCurp} no encontrado");

        var folio = await GenerarFolioUnicoAsync(ct);

        var canalizacion = new Canalizacion
        {
            Folio = folio,
            EstudianteCurp = dto.EstudianteCurp,
            Motivo = dto.Motivo,
            Departamento = dto.Departamento,
            PersonaRecibe = dto.PersonaRecibe,
            Estado = "REGISTRADA",
            FechaCreacion = DateTime.UtcNow,
            FechaUltimaActualizacion = DateTime.UtcNow,
        };

        await _repo.AddAsync(canalizacion, ct);

        await _repo.AddEventoAsync(new EventoCanalizacion
        {
            CanalizacionFolio = folio,
            Titulo = "Canalización registrada",
            Descripcion = $"Enviada a {dto.Departamento} ({dto.PersonaRecibe}).",
            Tipo = "info",
            Fecha = DateTime.UtcNow,
        }, ct);

        await _uow.SaveChangesAsync(ct);

        var creada = await _repo.GetByFolioAsync(folio, ct);
        return ToDto(creada!);
    }

    public async Task<CanalizacionDto> AvanzarEstadoAsync(string folio, string nuevoEstado, CancellationToken ct = default)
    {
        if (!EstadosValidos.Contains(nuevoEstado))
            throw new InvalidOperationException($"Estado '{nuevoEstado}' no válido");

        var c = await _repo.GetByFolioAsync(folio, ct)
            ?? throw new KeyNotFoundException($"Canalización {folio} no encontrada");

        c.Estado = nuevoEstado;
        c.FechaUltimaActualizacion = DateTime.UtcNow;

        _repo.Update(c);

        await _repo.AddEventoAsync(new EventoCanalizacion
        {
            CanalizacionFolio = folio,
            Titulo = $"Estado cambiado a {nuevoEstado}",
            Descripcion = "Actualización de estado.",
            Tipo = "success",
            Fecha = DateTime.UtcNow,
        }, ct);

        await _uow.SaveChangesAsync(ct);

        var actualizada = await _repo.GetByFolioAsync(folio, ct);
        return ToDto(actualizada!);
    }

    public async Task<EventoCanalizacionDto> AgregarEventoAsync(string folio, AgregarEventoDto dto, CancellationToken ct = default)
    {
        var c = await _repo.GetByFolioAsync(folio, ct)
            ?? throw new KeyNotFoundException($"Canalización {folio} no encontrada");

        var evento = new EventoCanalizacion
        {
            CanalizacionFolio = folio,
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            Tipo = dto.Tipo,
            Fecha = DateTime.UtcNow,
        };

        await _repo.AddEventoAsync(evento, ct);
        c.FechaUltimaActualizacion = DateTime.UtcNow;
        _repo.Update(c);

        await _uow.SaveChangesAsync(ct);

        return new EventoCanalizacionDto(evento.Id, evento.Titulo, evento.Descripcion, evento.Tipo, evento.Fecha);
    }

    private async Task<string> GenerarFolioUnicoAsync(CancellationToken ct)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var rnd = new Random();

        for (int intento = 0; intento < 10; intento++)
        {
            var year = DateTime.UtcNow.Year;
            var aleatorio = new string(Enumerable.Range(0, 3)
                .Select(_ => chars[rnd.Next(chars.Length)]).ToArray());

            var folio = $"CAN-{year}-{aleatorio}";

            if (!await _repo.ExisteFolioAsync(folio, ct))
                return folio;
        }

        throw new InvalidOperationException("No se pudo generar un folio único");
    }

    private static CanalizacionDto ToDto(Canalizacion c)
    {
        var nombre = $"{c.Estudiante?.Nombres} {c.Estudiante?.ApellidoPaterno} {c.Estudiante?.ApellidoMaterno}".Trim();

        var timeline = (c.Timeline ?? new List<EventoCanalizacion>())
            .OrderBy(t => t.Fecha)
            .Select(t => new EventoCanalizacionDto(t.Id, t.Titulo, t.Descripcion, t.Tipo, t.Fecha))
            .ToList();

        return new CanalizacionDto(
            c.Folio, c.CodigoVerificacion, c.EstudianteCurp, nombre, c.Motivo, c.Departamento,
            c.PersonaRecibe, c.Estado, c.FechaCreacion, c.FechaUltimaActualizacion,
            timeline);
    }

    public async Task<CanalizacionListaPdfDto> ObtenerListaParaPdfAsync(
    List<string> folios, CancellationToken ct = default)
{
    var lista = await _repo.BuscarAsync(null, null, null, ct);
    var filtrados = lista
        .Where(c => folios.Contains(c.Folio))
        .OrderByDescending(c => c.FechaUltimaActualizacion)
        .ToList();

    var items = filtrados.Select(c => new CanalizacionListItemDto(
        c.Folio,
        c.EstudianteCurp,
        $"{c.Estudiante?.Nombres} {c.Estudiante?.ApellidoPaterno} {c.Estudiante?.ApellidoMaterno}".Trim(),
        c.Departamento ?? "—",
        c.PersonaRecibe ?? "—",
        c.Motivo ?? "—",
        c.Estado,
        c.FechaCreacion,
        c.FechaUltimaActualizacion
    )).ToList();

    return new CanalizacionListaPdfDto(
        DateTime.Now,
        folios.Count > 0 ? $"{folios.Count} canalización(es) seleccionada(s)" : null,
        items
    );
}
}