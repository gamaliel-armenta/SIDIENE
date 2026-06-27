using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SidieneApi.Models
{
    public class Student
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
        [MaxLength(1)]
        public string Grado { get; set; } = string.Empty;  // "1","2","3"

        [Required]
        [MaxLength(1)]
        public string Grupo { get; set; } = string.Empty;  // "A".."F"

        [MaxLength(4)]
        public string? AnioIngreso { get; set; }

        [MaxLength(4)]
        public string? AnioEgreso { get; set; }

        [Required]
        [MaxLength(20)]
        public string Estatus { get; set; } = "ACTIVO";

        // Navegación
        public virtual ICollection<Incidencia> Incidencias { get; set; } = new List<Incidencia>();
        public virtual ICollection<Expediente> Expedientes { get; set; } = new List<Expediente>();
        public virtual ICollection<TutorEstudiante> Tutores { get; set; } = new List<TutorEstudiante>();
    }
}