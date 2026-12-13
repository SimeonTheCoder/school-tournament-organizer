using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Infrastructure.Data;
using TournamentOrganizer.Infrastructure.Data.Enums;
using TournamentOrganizer.Infrastructure.Data.Models;

public class FollowableService : IFollowableService
{
    private TournamentOrganizerDbContext dbContext;

    public FollowableService(TournamentOrganizerDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task Add(Followable entity)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Followable>> GetAll()
    {
        throw new NotImplementedException();
    }

    public Task<List<Followable>> GetAllFilterByType(FollowableType type)
    {
        throw new NotImplementedException();
    }

    public async Task<Followable> GetById(string id)
    {
        throw new NotImplementedException();
    }
}