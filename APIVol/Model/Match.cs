using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIVol.Model
{
    public class Match
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime MatchDate { get; set; }

        [MaxLength(100)]
        public string Location { get; set; } = string.Empty;

        // Счет
        public int HomeTeamScore { get; set; }
        public int AwayTeamScore { get; set; }

        // Простые внешние ключи
        public int HomeTeamId { get; set; }
        public int AwayTeamId { get; set; }
    }
}
