namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface IRemovable<T, IdType>
{
    public Task Remove(T entity);
    public Task RemoveById(IdType id);
}