namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface ISoftDelete<T, IdType>
{
    public Task<T> SetState(T entity, bool state);
    public Task<T> SetStateById(IdType id, bool state);
}