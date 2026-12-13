namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface IRemovable<T, IdType>
{
    public Task<T> Remove(T entity);
    public Task<T> RemoveById(IdType id);
}