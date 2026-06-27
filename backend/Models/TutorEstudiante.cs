using System.ComponentModel.DataAnnotations.Schema;

namespace SidieneApi.Models
{
    [Table("TutorEstudiante")]
    public class TutorEstudiante
    {
        [Column(Order = 0)]
        public string CurpTutor { get; set; } = string.Empty;

        [Column(Order = 1)]
        public string CurpEstudiante { get; set; } = string.Empty;

        public virtual Tutor Tutor { get; set; } = null!;
        public virtual Student Estudiante { get; set; } = null!;
    }
}