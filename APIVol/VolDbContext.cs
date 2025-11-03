using APIVol.Model;
using Microsoft.EntityFrameworkCore;

namespace APIVol
{
    public class VolDbContext: DbContext
    {
        public VolDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<Tournament> Tournaments { get; set; }



    }
}
