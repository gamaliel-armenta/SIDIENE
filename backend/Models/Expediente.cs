using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SidieneApi.Models
{
    public class Expediente
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(18)]
        public string IdEstudiante { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey(nameof(IdEstudiante))]
        public virtual Student? Estudiante { get; set; }
        public virtual ICollection<Incidencia> Incidencias { get; set; } = new List<Incidencia>();
    }
}