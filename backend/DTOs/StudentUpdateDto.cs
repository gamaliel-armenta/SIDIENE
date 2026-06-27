namespace SidieneApi.DTOs
{
    public class StudentUpdateDto
    {
        public string Nombres { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string? ApellidoMaterno { get; set; }
        public string Grado { get; set; } = string.Empty;
        public string Grupo { get; set; } = string.Empty;
        public string AnioIngreso { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }
}