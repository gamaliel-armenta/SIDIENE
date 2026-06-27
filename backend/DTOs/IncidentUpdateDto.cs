namespace SidieneApi.DTOs
{
    public class IncidentUpdateDto
    {
        public DateTime? Fecha { get; set; }
        public string NivelSeveridad { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }
}