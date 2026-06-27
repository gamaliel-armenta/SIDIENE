namespace SidieneApi.DTOs
{
    public class IncidentResponseDto
    {
        public int Id { get; set; }
        public string IdEstudiante { get; set; } = string.Empty;
        public string IdPersonal { get; set; } = string.Empty;
        public string NivelSeveridad { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string NombreEstudiante { get; set; } = string.Empty;
        public string NombrePersonal { get; set; } = string.Empty;
        public string Grado { get; set; } = string.Empty;
        public string Grupo { get; set; } = string.Empty;
    }
}