using System.ComponentModel.DataAnnotations;

namespace SidieneApi.Models
{
    public class Parentesco
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Tipo { get; set; } = string.Empty;

        public virtual ICollection<Tutor> Tutores { get; set; } = new List<Tutor>();
    }
}