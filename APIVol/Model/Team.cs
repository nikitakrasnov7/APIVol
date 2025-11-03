using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIVol.Model
{
    public class Team
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string City { get; set; } = null!;

        public DateTime FoundedDate { get; set; }

        // Связь один-ко-многим с Player
        public virtual ICollection<Player> Players { get; set; } = new List<Player>();
    }
}
