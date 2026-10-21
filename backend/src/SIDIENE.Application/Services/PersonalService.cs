using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Application.Services;

public class PersonalService : IPersonalService
{
    private readonly IPersonalRepository _repo;
    private readonly IUnitOfWork _uow;

    private static readonly string[] EstadosValidos = { "ACTIVO", "INACTIVO", "JUBILADO" };

    public PersonalService(IPersonalRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<List<PersonalDto>> BuscarAsync(string? rol, string? estado, string? q, CancellationToken ct = default)
    {
        var lista = await _repo.BuscarAsync(rol, estado, q, ct);
        return lista.Select(ToDto).ToList();
    }

    public async Task<PersonalDto?> GetByCurpAsync(string curp, CancellationToken ct = default)
    {
        var p = await _repo.GetByCurpAsync(curp, ct);
        return p is null ? null : ToDto(p);
    }

    public async Task<PersonalDto> CrearAsync(CrearPersonalDto dto, CancellationToken ct = default)
    {
        var curp = dto.Curp.ToUpperInvariant();
        var correo = dto.Correo.ToLowerInvariant();

        if (await _repo.ExisteCurpAsync(curp, ct))
            throw new InvalidOperationException($"Ya existe personal con CURP {curp}");

        if (await _repo.ExisteCorreoAsync(correo, ct))
            throw new InvalidOperationException($"Ya existe personal con correo {correo}");

        var personal = new Personal
        {
            Curp = curp,
            Nombres = dto.Nombres,
            ApellidoPaterno = dto.ApellidoPaterno,
            ApellidoMaterno = dto.ApellidoMaterno,
            Telefono = dto.Telefono,
            Correo = correo,
            Rol = dto.Rol,
            Estado = "ACTIVO",
            FechaIngreso = DateTime.UtcNow,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)   // ← NUEVO
        };

        await _repo.AddAsync(personal, ct);
        await _uow.SaveChangesAsync(ct);

        return ToDto(personal);
    }

    public async Task<PersonalDto> ActualizarAsync(string curp, ActualizarPersonalDto dto, CancellationToken ct = default)
    {
        var personal = await _repo.GetByCurpAsync(curp, ct)
            ?? throw new KeyNotFoundException($"Personal con CURP {curp} no encontrado");

        var correo = dto.Correo.ToLowerInvariant();

        // Si cambió el correo, verificar que no exista en otro registro
        if (personal.Correo != correo && await _repo.ExisteCorreoAsync(correo, ct))
            throw new InvalidOperationException($"Ya existe otro personal con correo {correo}");

        personal.Nombres = dto.Nombres;
        personal.ApellidoPaterno = dto.ApellidoPaterno;
        personal.ApellidoMaterno = dto.ApellidoMaterno;
        personal.Telefono = dto.Telefono;
        personal.Correo = correo;
        personal.Rol = dto.Rol;
        personal.Estado = dto.Estado;

        _repo.Update(personal);
        await _uow.SaveChangesAsync(ct);

        return ToDto(personal);
    }

    public async Task<PersonalDto> CambiarEstadoAsync(string curp, string nuevoEstado, CancellationToken ct = default)
    {
        if (!EstadosValidos.Contains(nuevoEstado))
            throw new InvalidOperationException(
                $"Estado '{nuevoEstado}' no válido. Válidos: {string.Join(", ", EstadosValidos)}");

        var personal = await _repo.GetByCurpAsync(curp, ct)
            ?? throw new KeyNotFoundException($"Personal con CURP {curp} no encontrado");

        personal.Estado = nuevoEstado;
        _repo.Update(personal);
        await _uow.SaveChangesAsync(ct);

        return ToDto(personal);
    }

    public async Task DeleteAsync(string curp, CancellationToken ct = default)
    {
        var personal = await _repo.GetByCurpAsync(curp, ct)
            ?? throw new KeyNotFoundException($"Personal con CURP {curp} no encontrado");

        _repo.Delete(personal);
        await _uow.SaveChangesAsync(ct);
    }

    private static PersonalDto ToDto(Personal p) => new(
        p.Curp, p.Nombres, p.ApellidoPaterno, p.ApellidoMaterno,
        p.Telefono, p.Correo, p.Rol, p.Estado, p.FechaIngreso);

        public async Task<PersonalListaPdfDto> ObtenerListaParaPdfAsync(
    List<string> curps, CancellationToken ct = default)
{
    var lista = await _repo.BuscarAsync(null, null, null, ct);
    var filtrados = lista
        .Where(p => curps.Contains(p.Curp))
        .OrderBy(p => p.ApellidoPaterno)
        .ThenBy(p => p.Nombres)
        .ToList();

    var items = filtrados.Select(p => new PersonalListItemDto(
        p.Curp,
        $"{p.Nombres} {p.ApellidoPaterno} {p.ApellidoMaterno}".Trim(),
        p.Rol,
        p.Estado,
        p.Telefono ?? "—",
        p.Correo ?? "—"
    )).ToList();

    return new PersonalListaPdfDto(
        DateTime.Now,
        curps.Count > 0 ? $"{curps.Count} registro(s) seleccionado(s)" : null,
        items
    );
}
}