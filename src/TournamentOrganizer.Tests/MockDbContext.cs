using Microsoft.EntityFrameworkCore;
using TournamentOrganizer.Infrastructure.Data;
using TournamentOrganizer.Infrastructure.Data.Models;

public class MockDbContext : TournamentOrganizerDbContext
{
    public MockDbContext(): base(new DbContextOptions<TournamentOrganizerDbContext>())
    {
        
    }

    public MockDbContext(DbContextOptions builder) : base(builder)
    {
        
    }

    public virtual new DbSet<Followable> Followable {
        get
        {
            return base.Followable;
        }
        private set
        {
            
        }
    }
}