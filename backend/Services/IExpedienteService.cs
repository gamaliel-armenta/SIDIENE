using SidieneApi.DTOs;

namespace SidieneApi.Services
{
    public interface IExpedienteService
    {
        Task<ExpedienteResponseDto?> GetByStudentCurpAsync(string curp);
        Task<ExpedienteResponseDto> CreateExpedienteIfNotExistsAsync(string idEstudiante);
        Task AddAcuerdoToIncidenciaAsync(int idIncidencia, AddAcuerdoDto dto);
        Task<List<StudentWithExpedienteDto>> GetStudentsWithExpedienteAsync(string grado, string grupo);
    }

    public class StudentWithExpedienteDto
    {
        public string Curp { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public int ExpedienteCount { get; set; }
    }
}