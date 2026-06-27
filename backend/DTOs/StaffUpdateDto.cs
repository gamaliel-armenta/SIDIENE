namespace SidieneApi.DTOs
{
    public class StaffUpdateDto
    {
        public string Nombres { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string? ApellidoMaterno { get; set; }
        public string Rol { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }
}