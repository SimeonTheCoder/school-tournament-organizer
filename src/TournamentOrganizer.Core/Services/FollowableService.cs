using Microsoft.EntityFrameworkCore;
using TournamentOrganizer.Core.Common;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Enums;
using TournamentOrganizer.Infrastructure.Data.Models;

public class FollowableService : IFollowableService
{
    private IRepository repository;

    public FollowableService(IRepository repository)
    {
        this.repository = repository;
    }

    public async Task Add(Followable entity)
    {
        if (await repository.ExistsForId<Followable>(entity.Id))
            throw new AlreadyExsistsException("Followable entity already exists!");

        await repository.Add(entity);
        await repository.SaveChanges();
    }

    public async Task<List<Followable>> GetAll(bool includeDisabled = false)
    {
        return await repository.AllAsNoTracking<Followable>().ToListAsync();
    }

    public async Task<List<Followable>> GetAllFilterByType(FollowableType type)
    {
        return await repository.AllAsNoTracking<Followable>().Where(e => e.FollowableType == type).ToListAsync();
    }

    public async Task<Followable> GetById(string id, bool includeDisabled = false)
    {
        if (!await repository.ExistsForId<Followable>(id))
            throw new NotFoundException("Followable entity not found!");
            
        return await repository.GetById<Followable>(id);
    }
}