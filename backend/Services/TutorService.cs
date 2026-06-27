using AutoMapper;
using SidieneApi.DTOs;
using SidieneApi.Models;
using SidieneApi.Repositories;

namespace SidieneApi.Services
{
    public class TutorService : ITutorService
    {
        private readonly ITutorRepository _repository;
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;

        public TutorService(ITutorRepository repository, IStudentRepository studentRepository, IMapper mapper)
        {
            _repository = repository;
            _studentRepository = studentRepository;
            _mapper = mapper;
        }

        public async Task<TutorResponseDto?> GetByCurpAsync(string curp)
        {
            var tutor = await _repository.GetByCurpAsync(curp);
            if (tutor == null) return null;
            var dto = _mapper.Map<TutorResponseDto>(tutor);
            dto.Estudiantes = tutor.Estudiantes.Select(e => e.CurpEstudiante).ToList();
            return dto;
        }

        public async Task<IEnumerable<TutorResponseDto>> GetAllAsync(string? searchQuery)
        {
            var tutors = await _repository.GetAllAsync(searchQuery);
            return _mapper.Map<IEnumerable<TutorResponseDto>>(tutors);
        }

        public async Task<IEnumerable<TutorResponseDto>> GetByStudentCurpAsync(string studentCurp)
        {
            var tutors = await _repository.GetByStudentCurpAsync(studentCurp);
            return _mapper.Map<IEnumerable<TutorResponseDto>>(tutors);
        }

        public async Task<TutorResponseDto> CreateAsync(TutorCreateDto dto)
        {
            // Validar que el CURP no exista
            var existing = await _repository.GetByCurpAsync(dto.Curp);
            if (existing != null)
                throw new InvalidOperationException("Ya existe un tutor con ese CURP");

            // Validar que los estudiantes existan
            foreach (var curp in dto.Estudiantes)
            {
                var student = await _studentRepository.GetByCurpAsync(curp);
                if (student == null)
                    throw new InvalidOperationException($"El estudiante con CURP {curp} no existe");
            }

            var tutor = _mapper.Map<Tutor>(dto);
            await _repository.AddAsync(tutor);
            await _repository.SaveChangesAsync();

            // Agregar relaciones con estudiantes
            foreach (var curp in dto.Estudiantes)
            {
                await _repository.AddTutorStudentRelationAsync(tutor.Curp, curp);
            }
            await _repository.SaveChangesAsync();

            return await GetByCurpAsync(tutor.Curp);
        }

        public async Task<TutorResponseDto> UpdateAsync(string curp, TutorUpdateDto dto)
        {
            var tutor = await _repository.GetByCurpAsync(curp);
            if (tutor == null) throw new KeyNotFoundException("Tutor no encontrado");

            _mapper.Map(dto, tutor);
            await _repository.UpdateAsync(tutor);

            // Actualizar relaciones con estudiantes: eliminar las que no están y agregar las nuevas
            var currentStudents = tutor.Estudiantes.Select(te => te.CurpEstudiante).ToHashSet();
            var newStudents = dto.Estudiantes.ToHashSet();

            var toRemove = currentStudents.Except(newStudents);
            var toAdd = newStudents.Except(currentStudents);

            foreach (var studentCurp in toRemove)
                await _repository.RemoveTutorStudentRelationAsync(curp, studentCurp);
            foreach (var studentCurp in toAdd)
                await _repository.AddTutorStudentRelationAsync(curp, studentCurp);

            await _repository.SaveChangesAsync();
            return await GetByCurpAsync(curp);
        }

        public async Task DeleteAsync(string curp)
        {
            await _repository.DeleteAsync(curp);
            await _repository.SaveChangesAsync();
        }
    }
}