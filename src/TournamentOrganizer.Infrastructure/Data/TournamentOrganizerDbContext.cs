using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Infrastructure.Data;

public class TournamentOrganizerDbContext : IdentityDbContext<User, UserRole, string>
{
    public TournamentOrganizerDbContext(DbContextOptions builder)
        : base(builder) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Followable> Followable {get; set;}
    
    public DbSet<UserFollowed> UserFollowed {get; set;}

    public DbSet<Sport> Sports {get; set;}

    public DbSet<Team> Teams {get; set;}
    
    public DbSet<Tournament> Tournaments {get; set;}

    public DbSet<Round> Rounds {get; set;}
    
    public DbSet<RoundTree> Brackets {get; set;}
    
    public DbSet<Enrollment> Enrollments {get; set;}
}
