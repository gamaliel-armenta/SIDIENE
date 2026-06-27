namespace SidieneApi.DTOs
{
    public class ExpedienteResponseDto
    {
        public int Id { get; set; }
        public string IdEstudiante { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public StudentInfoDto? Estudiante { get; set; }
        public List<IncidenciaInfoDto> Incidencias { get; set; } = new();
    }

    public class StudentInfoDto
    {
        public string Curp { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public string Grado { get; set; } = string.Empty;
        public string Grupo { get; set; } = string.Empty;
    }

    public class IncidenciaInfoDto
    {
        public int Id { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public string NivelSeveridad { get; set; } = string.Empty;
        public List<AcuerdoInfoDto> Acuerdos { get; set; } = new();
    }

    public class AcuerdoInfoDto
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }
}