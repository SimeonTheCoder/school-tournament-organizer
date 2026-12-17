using TournamentOrganizer.Core.Common;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Services;

public class TournamentService : ITournamentService
{
    private readonly IRepository repository;

    public TournamentService(IRepository repository)
    {
        this.repository = repository;
    }

    public async Task Add(Tournament entity)
    {
        Followable followable = new()
        {
            FollowableType = Infrastructure.Data.Enums.FollowableType.Tournament
        };

        await repository.Add(followable);
        await repository.SaveChanges();

        entity.Followable = followable;
        entity.FollowableId = followable.Id;

        await repository.Add(entity);
        await repository.SaveChanges();
    }

    public async Task<Tournament> SetState(Tournament entity, bool state)
    {
        if (!await repository.ExistsForId<Tournament>(entity.Id))
            throw new NotFoundException("Tournament not found!");

        entity.IsActive = state;
        await repository.SaveChanges();

        return entity;
    }

    public async Task<Tournament> SetStateById(string id, bool state)
    {
        var tournament = await repository.GetById<Tournament>(id);
        tournament.IsActive = state;

        await repository.SaveChanges();
        
        return tournament;
    }

    public async Task<List<Tournament>> GetAll(bool includeDisabled = false)
    {
        return await repository.AllAsNoTracking<Tournament>().Where(t => t.IsActive || includeDisabled).ToListAsync();
    }

    public async Task<Tournament> GetById(string id, bool includeDisabled = false)
    {
        var tournament = await repository.GetById<Tournament>(id);

        if (tournament == null || (!tournament.IsActive && !includeDisabled))
            throw new NotFoundException("Tournament not found!");

        return tournament;
    }

    public async Task Update(Tournament entity)
    {
        await repository.UpdateById(entity.Id, entity);
    }
}