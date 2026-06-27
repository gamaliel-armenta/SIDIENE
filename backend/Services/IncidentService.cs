using AutoMapper;
using SidieneApi.DTOs;
using SidieneApi.Models;
using SidieneApi.Repositories;

namespace SidieneApi.Services
{
    public class IncidentService : IIncidentService
    {
        private readonly IIncidentRepository _repository;
        private readonly IStudentRepository _studentRepository;
        private readonly IStaffRepository _staffRepository;
        private readonly IExpedienteService _expedienteService;
        private readonly IMapper _mapper;

        public IncidentService(IIncidentRepository repository,
                            IStudentRepository studentRepository,
                            IStaffRepository staffRepository,
                            IExpedienteService expedienteService,
                            IMapper mapper)
        {
            _repository = repository;
            _studentRepository = studentRepository;
            _staffRepository = staffRepository;
            _expedienteService = expedienteService;
            _mapper = mapper;
        }
        public async Task<IncidentResponseDto?> GetByIdAsync(int id)
        {
            var incident = await _repository.GetByIdAsync(id);
            return _mapper.Map<IncidentResponseDto?>(incident);
        }

        public async Task<IEnumerable<IncidentResponseDto>> GetAllAsync(string? fecha, string? nombre, string? severidad)
        {
            var incidents = await _repository.GetAllAsync(fecha, nombre, severidad);
            return incidents.Select(i => new IncidentResponseDto
            {
                Id = i.Id,
                IdEstudiante = i.IdEstudiante,
                IdPersonal = i.IdPersonal,
                NivelSeveridad = i.NivelSeveridad,
                Motivo = i.Motivo,
                Descripcion = i.Descripcion,
                Fecha = i.Fecha,
                Estado = i.Estado,
                NombreEstudiante = i.Estudiante?.Nombres ?? "N/A",
                NombrePersonal = i.Personal?.Nombres ?? "N/A",
                Grado = i.Estudiante?.Grado ?? "",
                Grupo = i.Estudiante?.Grupo ?? ""
            });
        }

        public async Task<IncidentResponseDto> CreateAsync(IncidentCreateDto dto)
        {
            // Validar que estudiante exista
            var student = await _studentRepository.GetByCurpAsync(dto.IdEstudiante);
            if (student == null)
                throw new InvalidOperationException("El estudiante no existe");

            // Validar que personal exista
            var staff = await _staffRepository.GetByCurpAsync(dto.IdPersonal);
            if (staff == null)
                throw new InvalidOperationException("El personal no existe");

            // Validar severidad
            var validSeverities = new[] { "LEVE", "SEVERO", "GRAVE" };
            if (!validSeverities.Contains(dto.NivelSeveridad.ToUpper()))
                throw new InvalidOperationException("Nivel de severidad inválido");

            // ✅ Crear o recuperar el expediente del estudiante
            var expediente = await _expedienteService.CreateExpedienteIfNotExistsAsync(dto.IdEstudiante);


            var incident = new Incidencia
            {
                IdEstudiante = dto.IdEstudiante,
                IdPersonal = dto.IdPersonal,
                NivelSeveridad = dto.NivelSeveridad.ToUpper(),
                Motivo = dto.Motivo,
                Descripcion = dto.Descripcion,
                Fecha = dto.Fecha ?? DateTime.Now,
                Estado = "PENDIENTE",
                ExpedienteId = expediente.Id
            };

            // Crear expediente si no existe
            if (_expedienteService != null)
            {
                await _expedienteService.CreateExpedienteIfNotExistsAsync(dto.IdEstudiante);
            }
            else
            {
                // Log de error o lanzar excepción
                throw new InvalidOperationException("ExpedienteService no está disponible");
            }

            await _repository.AddAsync(incident);
            await _repository.SaveChangesAsync();

            return await GetByIdAsync(incident.Id);
        }

        public async Task<IncidentResponseDto> UpdateAsync(int id, IncidentUpdateDto dto)
        {
            var incident = await _repository.GetByIdAsync(id);
            if (incident == null)
                throw new KeyNotFoundException("Incidencia no encontrada");
            if (incident.Estado == "ACTUALIZADO")
                throw new InvalidOperationException("La incidencia ya fue actualizada y no puede modificarse");

            incident.Fecha = dto.Fecha ?? incident.Fecha;
            incident.NivelSeveridad = dto.NivelSeveridad;
            incident.Motivo = dto.Motivo;
            incident.Descripcion = dto.Descripcion;
            incident.Estado = "ACTUALIZADO";
            await _repository.UpdateAsync(incident);
            await _repository.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
            await _repository.SaveChangesAsync();
        }
    }
}