using TournamentOrganizer.Core.Common;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Services;

public class TeamService : ITeamService
{
    private readonly IRepository repository;

    public TeamService(IRepository repository)
    {
        this.repository = repository;
    }

    public async Task Add(Team entity)
    {
        Followable followable = new()
        {
            FollowableType = Infrastructure.Data.Enums.FollowableType.Team
        };

        entity.Followable = followable;
        entity.FollowableId = followable.Id;

        await repository.Add(entity);
        await repository.SaveChanges();
    }

    public async Task<List<Team>> GetAll(bool includeDisabled = false)
    {
        return await repository.AllAsNoTracking<Team>().Where(t => t.Active || includeDisabled).ToListAsync();
    }

    public async Task<Team> GetById(string id, bool includeDisabled = false)
    {
        var team = await repository.GetById<Team>(id);
        if (team == null || (!team.Active && !includeDisabled)) throw new NotFoundException("Team not found!");

        return team;
    }

    public async Task<Team> SetState(Team entity, bool state)
    {
        if (!await repository.ExistsForId<Team>(entity.Id))
            throw new NotFoundException("Team not found!");

        entity.Active = state;

        await repository.SaveChanges();
        return entity;
    }

    public async Task<Team> SetStateById(string id, bool state)
    {
        var team = await repository.GetById<Team>(id);
        team.Active = state;

        await repository.SaveChanges();
        return team;
    }

    public async Task Update(Team entity)
    {
        if (!await repository.ExistsForId<Team>(entity.Id))
            throw new NotFoundException("Team not found!");

        await repository.UpdateById(entity.Id, entity);
        await repository.SaveChanges();
    }
}