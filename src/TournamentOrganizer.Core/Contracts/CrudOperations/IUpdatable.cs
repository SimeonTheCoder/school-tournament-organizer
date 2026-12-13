namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface IUpdatableOperations<T>
{
    public Task Update(T entity);
}