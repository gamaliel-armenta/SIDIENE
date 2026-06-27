using System.ComponentModel.DataAnnotations;

namespace SidieneApi.Models
{
    public class Incidencia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(18)]
        public string IdEstudiante { get; set; } = string.Empty;

        [Required]
        [StringLength(18)]
        public string IdPersonal { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string NivelSeveridad { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Motivo { get; set; } = string.Empty;

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.Now;

        [MaxLength(20)]
        public string Estado { get; set; } = "PENDIENTE";

        public virtual Student Estudiante { get; set; } = null!;
        public virtual Staff Personal { get; set; } = null!;
        public virtual ICollection<Acuerdo> Acuerdos { get; set; } = new List<Acuerdo>();
        // Si usas ExpedienteIncidencia, agrega la navegación aquí
        public int? ExpedienteId { get; set; }  // nullable por si alguna incidencia es anterior a la creación del expediente
        public virtual Expediente? Expediente { get; set; }

    }
}