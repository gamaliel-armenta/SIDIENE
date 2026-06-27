using AutoMapper;
using SidieneApi.DTOs;
using SidieneApi.Models;
using SidieneApi.Repositories;

namespace SidieneApi.Services
{
    public class StaffService : IStaffService
    {
        private readonly IStaffRepository _repository;
        private readonly IMapper _mapper;

        public StaffService(IStaffRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<StaffResponseDto?> GetByCurpAsync(string curp)
        {
            var staff = await _repository.GetByCurpAsync(curp);
            return _mapper.Map<StaffResponseDto?>(staff);
        }

        public async Task<IEnumerable<StaffResponseDto>> GetAllAsync(string? searchQuery, string? rol)
        {
            var staffList = await _repository.GetAllAsync(searchQuery, rol);
            return _mapper.Map<IEnumerable<StaffResponseDto>>(staffList);
        }

        public async Task<StaffResponseDto> CreateAsync(StaffCreateDto dto)
        {
            // Verificar duplicado
            var existing = await _repository.GetByCurpAsync(dto.Curp);
            if (existing != null)
                throw new InvalidOperationException("Ya existe un miembro del personal con ese CURP");

            var staff = _mapper.Map<Staff>(dto);
            staff.Estatus = "ACTIVO";
            // La contraseña por defecto podría ser el teléfono o un valor fijo; mejor que el usuario la cambie después.
            // Como no viene en el DTO, asignamos una contraseña por defecto (hash de "123456").
            staff.Contrasenia = BCrypt.Net.BCrypt.HashPassword("1234567890");

            await _repository.AddAsync(staff);
            await _repository.SaveChangesAsync();
            return _mapper.Map<StaffResponseDto>(staff);
        }

        public async Task<StaffResponseDto> UpdateAsync(string curp, StaffUpdateDto dto)
        {
            var staff = await _repository.GetByCurpAsync(curp);
            if (staff == null)
                throw new KeyNotFoundException("Personal no encontrado");

            _mapper.Map(dto, staff);
            await _repository.UpdateAsync(staff);
            await _repository.SaveChangesAsync();
            return _mapper.Map<StaffResponseDto>(staff);
        }

        public async Task DeleteAsync(string curp)
        {
            await _repository.DeleteAsync(curp);
            await _repository.SaveChangesAsync();
        }
    }
}