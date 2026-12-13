namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface ISoftDelete<T, IdType>
{
    public Task<T> Disable(T entity);
    public Task<T> DisableById(IdType id);
}