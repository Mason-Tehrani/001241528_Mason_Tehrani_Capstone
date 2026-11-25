using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _001241528_Mason_Tehrani_Capstone.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<_001241528_Mason_Tehrani_Capstone.Models.Set> Set { get; set; } = default!;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<CardQuality> CardQualities { get; set; }
        public DbSet<CardRarity> CardRarities { get; set; }
        public DbSet<EntryLog> EntryLogs { get; set; }
        public DbSet<ErrorLog> ErrorLogs { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Set> Sets { get; set; }

        public DbSet<YgoProCard> YgoProCards { get; set; }
        public DbSet<YgoProImage> YgoProImages { get; set; }

    }
}
