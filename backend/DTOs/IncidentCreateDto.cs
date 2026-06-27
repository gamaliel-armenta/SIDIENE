namespace SidieneApi.DTOs
{
    public class IncidentCreateDto
    {
        public string IdEstudiante { get; set; } = string.Empty;
        public string IdPersonal { get; set; } = string.Empty;
        public string NivelSeveridad { get; set; } = string.Empty; // LEVE, SEVERO, GRAVE
        public string Motivo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime? Fecha { get; set; }
    }
}