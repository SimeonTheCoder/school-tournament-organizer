using Microsoft.EntityFrameworkCore;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data;

namespace TournamentOrganizer.Core.Common;

public class Repository : IRepository
{
    private readonly TournamentOrganizerDbContext _context;

    public Repository(TournamentOrganizerDbContext context)
    {
        _context = context;
    }

    private DbSet<T> DbSet<T>() where T : class
    {
        return _context.Set<T>();
    }

    public async Task Add<T>(T entity) where T : class
    {
        await DbSet<T>().AddAsync(entity);
    }

    public IAsyncEnumerable<T> All<T>() where T : class
    {
        return DbSet<T>().ToAsyncEnumerable();
    }

    public IAsyncEnumerable<T> AllAsNoTracking<T>() where T : class
    {
        return DbSet<T>().AsNoTracking().ToAsyncEnumerable();
    }

    public async Task DeleteById<T>(string id) where T : class
    {
        T entity = await GetById<T>(id);

        DbSet<T>().Remove(entity);
    }

    public async Task DeleteByIdInt<T>(int id) where T : class
    {
        T entity = await GetByIdInt<T>(id);

        DbSet<T>().Remove(entity);
    }

    public async Task<T> GetById<T>(string id) where T : class
    {
        T? result = await DbSet<T>().FindAsync(id);
        if (result == null) throw new NotFoundException();

        return result;
    }

    public async Task<T> GetByIdInt<T>(int id) where T : class
    {
        T? result = await DbSet<T>().FindAsync(id);
        if (result == null) throw new NotFoundException();

        return result;
    }

    public async Task UpdateById<T>(string id, T entity) where T : class
    {
        if (GetById<T>(id) == null) throw new NotFoundException();
        DbSet<T>().Update(entity);
    }

    public async Task UpdateByIdInt<T>(int id, T entity) where T : class
    {
        if (GetByIdInt<T>(id) == null) throw new NotFoundException();
        DbSet<T>().Update(entity);
    }

    public async Task SaveChanges()
    {
        await _context.SaveChangesAsync();
    }
}