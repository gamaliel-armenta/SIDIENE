namespace SidieneApi.DTOs
{
    public class TutorUpdateDto
    {
        public string Nombres { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string? ApellidoMaterno { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int ParentescoId { get; set; }
        public List<string> Estudiantes { get; set; } = new();
    }
}