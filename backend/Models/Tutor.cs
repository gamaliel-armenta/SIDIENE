using System.ComponentModel.DataAnnotations;

namespace SidieneApi.Models
{
    public class Tutor
    {
        [Key]
        [StringLength(18)]
        public string Curp { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? ApellidoMaterno { get; set; }

        [Required]
        [MaxLength(15)]
        public string Telefono { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        public int ParentescoId { get; set; }

        public virtual Parentesco Parentesco { get; set; } = null!;
        public virtual ICollection<TutorEstudiante> Estudiantes { get; set; } = new List<TutorEstudiante>();
    }
}