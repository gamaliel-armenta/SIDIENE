namespace SidieneApi.DTOs
{
    public class TutorResponseDto
    {
        public string Curp { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int ParentescoId { get; set; }
        public string Parentesco { get; set; } = string.Empty;
        public List<string> Estudiantes { get; set; } = new();
    }
}