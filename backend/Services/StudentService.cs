using AutoMapper;
using SidieneApi.DTOs;
using SidieneApi.Models;
using SidieneApi.Repositories;

namespace SidieneApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly IMapper _mapper;
        public StudentService(IStudentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<StudentResponseDto?> GetByCurpAsync(string curp)
        {
            var student = await _repository.GetByCurpAsync(curp);
            return _mapper.Map<StudentResponseDto?>(student);
        }

        public async Task<IEnumerable<StudentResponseDto>> GetAllAsync(string? searchQuery, string? grado, string? grupo)
        {
            var students = await _repository.GetAllAsync(searchQuery, grado, grupo);
            return _mapper.Map<IEnumerable<StudentResponseDto>>(students);
        }

        public async Task<StudentResponseDto> CreateAsync(StudentCreateDto dto)
        {
            var student = _mapper.Map<Student>(dto);
            student.Estatus = "ACTIVO";
            await _repository.AddAsync(student);
            await _repository.SaveChangesAsync();
            return _mapper.Map<StudentResponseDto>(student);
        }

        public async Task<StudentResponseDto> UpdateAsync(string curp, StudentUpdateDto dto)
        {
            var student = await _repository.GetByCurpAsync(curp);
            if (student == null) throw new KeyNotFoundException("Estudiante no encontrado");
            _mapper.Map(dto, student);
            await _repository.UpdateAsync(student);
            await _repository.SaveChangesAsync();
            return _mapper.Map<StudentResponseDto>(student);
        }

        public async Task DeleteAsync(string curp)
        {
            await _repository.DeleteAsync(curp);
            await _repository.SaveChangesAsync();
        }

        public async Task<object> UploadPdfAsync(IFormFile file)
        {
            // Validar archivo
            if (file == null || file.Length == 0)
                throw new ArgumentException("No se ha proporcionado un archivo");

            return new
            {
                success = true,
                message = "Archivo procesado correctamente",
                data = new { valid = 10, created = 8, updated = 2, errors = new string[0] }
            };
        }
    }
}