namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface ISoftDelete<T, IdType>
{
    public Task<T> Disable(T entity);
    public Task<T> DisableById(IdType id);

    public Task<T> Restore(T entity);
    public Task<T> RestoreById(IdType id);
}