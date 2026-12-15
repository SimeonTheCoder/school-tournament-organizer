using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using TournamentOrganizer.Core.Common;
using TournamentOrganizer.Core.Exceptions;

public class MockRepository : IRepository
{
    private object list = null!;
    private object pending = null!;

    public virtual void Setup<T>(List<T> list)
    {
        this.list = list.Select(e => e).ToList();
        this.pending = list.Select(e => e).ToList();
    }

    private DbSet<T> DbSet<T>() where T:class
    {
        throw new NotImplementedException();
    }

    public virtual async Task Add<T>(T entity) where T : class
    {
        ((List<T>) pending).Add(entity);
    }

    public virtual IAsyncEnumerable<T> All<T>() where T : class
    {
        return ((List<T>) list).ToAsyncEnumerable();
    }

    public virtual IAsyncEnumerable<T> AllAsNoTracking<T>() where T : class
    {
        return ((List<T>) list).ToAsyncEnumerable();
    }

    public virtual async Task DeleteById<T>(string id) where T : class
    {
        T entity = await GetById<T>(id);
        (pending as List<T>)!.Remove(entity);
    }

    public virtual async Task DeleteById<T>(int id) where T : class
    {
        T entity = await GetById<T>(id);
        (pending as List<T>)!.Remove(entity);
    }

    public virtual async Task<T> GetById<T>(string id) where T : class
    {
        T? result = (list as List<T>)!.FirstOrDefault(
            e => ((string) e.GetType().GetProperty("Id")!.GetValue(e)!) == id
        );

        if (result == null) throw new NotFoundException();

        return result;
    }

    public virtual async Task<T> GetById<T>(int id) where T : class
    {
        T? result = (list as List<T>)!.FirstOrDefault(
            e => ((int) e.GetType().GetProperty("Id")!.GetValue(e)!) == id
        );

        if (result == null) throw new NotFoundException();

        return result;
    }

    public virtual async Task UpdateById<T>(string id, T entity) where T : class
    {
        T? result = await GetById<T>(id);
        if (result == null) throw new NotFoundException();

        (pending as List<T>)![(pending as List<T>)!.IndexOf(result)] = entity;
    }

    public virtual async Task UpdateById<T>(int id, T entity) where T : class
    {
        T? result = await GetById<T>(id);
        if (result == null) throw new NotFoundException();

        (pending as List<T>)![(pending as List<T>)!.IndexOf(result)] = entity;
    }

    public virtual async Task SaveChanges()
    {
        Type type = pending.GetType().GetGenericArguments()[0];
        Type listType = typeof(List<>).MakeGenericType(type);

        list = Activator.CreateInstance(listType, [pending])!;
        pending = Activator.CreateInstance(listType, [pending])!;
    }

    public async Task<bool> ExistsForId<T>(string id) where T : class
    {
        return (list as List<T>)!.Any(
            e => ((string) e.GetType().GetProperty("Id")!.GetValue(e)!) == id
        );
    }

    public async Task<bool> ExistsForId<T>(int id) where T : class
    {
        return (list as List<T>)!.Any(
            e => ((int) e.GetType().GetProperty("Id")!.GetValue(e)!) == id
        );
    }
}