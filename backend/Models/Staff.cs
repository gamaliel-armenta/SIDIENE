    using System.ComponentModel.DataAnnotations;

namespace SidieneApi.Models
{
    public class Staff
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

        [Required]
        [MaxLength(30)]
        public string Rol { get; set; } = string.Empty; // DIRECTIVO, PREFECTO, DOCENTE, TRABAJADOR SOCIAL

        [Required]
        [MaxLength(20)]
        public string Estatus { get; set; } = "ACTIVO";

        [Required]
        [MaxLength(255)]
        public string Contrasenia { get; set; } = string.Empty; // hash

        public virtual ICollection<Incidencia> Incidencias { get; set; } = new List<Incidencia>();
    }
}