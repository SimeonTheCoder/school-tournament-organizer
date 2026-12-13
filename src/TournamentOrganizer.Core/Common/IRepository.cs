namespace TournamentOrganizer.Core.Common;

public interface IRepository
{
    IAsyncEnumerable<T> All<T>() where T : class;
    IAsyncEnumerable<T> AllAsNoTracking<T>() where T : class;
    Task<T> GetById<T>(string id) where T : class;
    Task<T> GetByIdInt<T>(int id) where T : class;
    Task Add<T>(T entity) where T : class;
    Task UpdateById<T>(string id, T entity) where T : class;
    Task UpdateByIdInt<T>(int id, T entity) where T : class;
    Task DeleteById<T>(string id) where T : class;
    Task DeleteByIdInt<T>(int id) where T : class;
    Task SaveChanges();
}