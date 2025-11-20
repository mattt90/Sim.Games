namespace Sim.Games.Data.Entities;

using Microsoft.EntityFrameworkCore;
using Sim.Games.Data.Models;

public class GameDbContext : DbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options)
    {
    }

    public DbSet<Location> Locations { get; set; }
    public DbSet<TeamName> TeamNames { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<League> Leagues { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       // modelBuilder.HasDefaultSchema("sim");

        modelBuilder.Entity<Location>();

        modelBuilder.Entity<TeamName>();

        modelBuilder.Entity<Player>();

        modelBuilder.Entity<Team>();

        modelBuilder.Entity<League>()
            .Property(e => e.Type)
            .HasConversion<int>();

        modelBuilder.Entity<Conference>();
        modelBuilder.Entity<Division>();

        // Setting a primary key in OurHero model
        //modelBuilder.Entity<OurHero>().HasKey(x => x.Id);

        // Inserting record in OurHero table
        /**
        modelBuilder.Entity<OurHero>().HasData(
            new OurHero
            {
                Id = 1,
                FirstName = "System",
                LastName = "",
                IsActive = true,
            });
        **/
    }
}
