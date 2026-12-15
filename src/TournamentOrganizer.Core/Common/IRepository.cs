namespace TournamentOrganizer.Core.Common;

public interface IRepository
{
    IAsyncEnumerable<T> All<T>() where T : class;
    IAsyncEnumerable<T> AllAsNoTracking<T>() where T : class;
    Task<T> GetById<T>(string id) where T : class;
    Task<T> GetById<T>(int id) where T : class;
    Task Add<T>(T entity) where T : class;
    Task UpdateById<T>(string id, T entity) where T : class;
    Task UpdateById<T>(int id, T entity) where T : class;
    Task DeleteById<T>(string id) where T : class;
    Task DeleteById<T>(int id) where T : class;
    Task SaveChanges();
    Task<bool> ExistsForId<T>(string id) where T : class;
    Task<bool> ExistsForId<T>(int id) where T : class;
}