namespace SidieneApi.DTOs
{
    public class StaffCreateDto
    {
        public string Curp { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string? ApellidoMaterno { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }
}