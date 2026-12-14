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

    public async Task<List<Sport>> GetAll()
    {
        return await repository.AllAsNoTracking<Sport>().ToListAsync();
    }

    public async Task<Sport> GetById(string id)
    {
        return await repository.GetById<Sport>(id);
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
}