using TournamentOrganizer.Core.Common;
using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Services;

public class SportService : ISportService
{
    private IRepository repository;

    public SportService(IRepository repository)
    {
        this.repository = repository;
    }

    public async Task Add(Sport entity)
    {
        if (await repository.AllAsNoTracking<Sport>().AnyAsync(e => e.Id == entity.Id))
            throw new AlreadyExsistsException("Sport already added!");

        await repository.Add(entity);
        await repository.SaveChanges();
    }

    public async Task<Sport> Disable(Sport entity)
    {
        entity.Active = false;
        await repository.SaveChanges();

        return entity;
    }

    public async Task<Sport> DisableById(string id)
    {
        Sport entity = await GetById(id);
        entity.Active = false;

        await repository.SaveChanges();

        return entity;
    }

    public async Task<List<Sport>> GetAll(bool includeDisabled = false)
    {
        return await repository.AllAsNoTracking<Sport>().Where(s => s.Active || includeDisabled).ToListAsync();
    }

    public async Task<Sport> GetById(string id, bool includeDisabled = false)
    {
        var sport = await repository.GetById<Sport>(id);
        if (!sport.Active && !includeDisabled) throw new NotFoundException($"Sport with id {id} not found!");

        return sport;
    }

    public async Task Remove(Sport entity)
    {
        await repository.DeleteById<Sport>(entity.Id);
        await repository.SaveChanges();
    }

    public async Task RemoveById(string id)
    {
        await repository.DeleteById<Sport>(id);
        await repository.SaveChanges();
    }

    public async Task<Sport> Restore(Sport entity)
    {
        entity.Active = true;
        await repository.SaveChanges();

        return entity;
    }

    public async Task<Sport> RestoreById(string id)
    {
        Sport entity = await GetById(id);
        entity.Active = true;

        await repository.SaveChanges();

        return entity;
    }

    public async Task Update(Sport entity)
    {
        Sport obj = await GetById(entity.Id);
        
        obj.Name = entity.Name;
        obj.Active = entity.Active;
        obj.AddedByUser = entity.AddedByUser;
        obj.AddedByUserId = entity.AddedByUserId;
        obj.AddedOn = entity.AddedOn;
        obj.ScoringType = entity.ScoringType;
        obj.FollowableId = entity.FollowableId;
        obj.Followable = entity.Followable;
    }
}