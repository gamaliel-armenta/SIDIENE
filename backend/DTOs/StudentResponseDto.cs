namespace SidieneApi.DTOs
{
    public class StudentResponseDto
    {
        public string Curp { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public string Grado { get; set; } = string.Empty;
        public string Grupo { get; set; } = string.Empty;
        public string AnioIngreso { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }
}