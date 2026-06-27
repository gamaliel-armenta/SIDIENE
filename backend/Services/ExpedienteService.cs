using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SidieneApi.Data;
using SidieneApi.DTOs;
using SidieneApi.Models;
using SidieneApi.Repositories;

namespace SidieneApi.Services
{
    public class ExpedienteService : IExpedienteService
    {
        private readonly IExpedienteRepository _expedienteRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ExpedienteService(IExpedienteRepository expedienteRepository,
                                 IStudentRepository studentRepository,
                                 AppDbContext context,
                                 IMapper mapper)
        {
            _expedienteRepository = expedienteRepository;
            _studentRepository = studentRepository;
            _context = context;
            _mapper = mapper;
        }

        public async Task<ExpedienteResponseDto?> GetByStudentCurpAsync(string curp)
        {
            var expediente = await _expedienteRepository.GetByStudentCurpAsync(curp);
            return _mapper.Map<ExpedienteResponseDto?>(expediente);
        }

        public async Task<ExpedienteResponseDto> CreateExpedienteIfNotExistsAsync(string idEstudiante)
        {
            var existing = await _expedienteRepository.GetByStudentCurpAsync(idEstudiante);
            if (existing != null)
                return _mapper.Map<ExpedienteResponseDto>(existing);

            var expediente = new Expediente
            {
                IdEstudiante = idEstudiante,
                FechaCreacion = DateTime.Now
            };
            await _expedienteRepository.AddAsync(expediente);
            await _expedienteRepository.SaveChangesAsync();

            // Recargar con relaciones
            var created = await _expedienteRepository.GetByStudentCurpAsync(idEstudiante);
            return _mapper.Map<ExpedienteResponseDto>(created);
        }

        public async Task AddAcuerdoToIncidenciaAsync(int idIncidencia, AddAcuerdoDto dto)
        {
            var incidencia = await _context.Incidencias.FindAsync(idIncidencia);
            if (incidencia == null)
                throw new KeyNotFoundException("Incidencia no encontrada");

            var acuerdo = new Acuerdo
            {
                Descripcion = dto.Descripcion,
                Estatus = dto.Estatus,
                FechaCreacion = DateTime.Now,
                IncidenciaId = idIncidencia
            };
            _context.Acuerdos.Add(acuerdo);
            await _context.SaveChangesAsync();
        }

        public async Task<List<StudentWithExpedienteDto>> GetStudentsWithExpedienteAsync(string grado, string grupo)
        {
            var query = from e in _context.Expedientes
                        join s in _context.Students on e.IdEstudiante equals s.Curp
                        where s.Grado == grado && s.Grupo == grupo
                        select new StudentWithExpedienteDto
                        {
                            Curp = s.Curp,
                            Nombres = s.Nombres,
                            ApellidoPaterno = s.ApellidoPaterno,
                            ApellidoMaterno = s.ApellidoMaterno ?? "",
                            ExpedienteCount = e.Incidencias.Count
                        };
            return await query.ToListAsync();
        }
    }
}