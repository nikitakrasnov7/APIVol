using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIVol.Model
{
    public class Player
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = null!;

        [Range(15, 45)]
        public int Age { get; set; }

        [Required]
        [MaxLength(20)]
        public string Position { get; set; } = null!;

        // Внешний ключ для связи один-ко-многим
        public int TeamId { get; set; }

        // Навигационное свойство
        public virtual Team Team { get; set; } = null!;
    }
}
