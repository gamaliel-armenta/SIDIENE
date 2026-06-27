using System.ComponentModel.DataAnnotations;

namespace SidieneApi.Models
{
    public class Acuerdo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Estatus { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required]
        public int IncidenciaId { get; set; }

        public virtual Incidencia Incidencia { get; set; } = null!;
    }
}