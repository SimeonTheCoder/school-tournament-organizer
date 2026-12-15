namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface IUpdatable<T>
{
    public Task Update(T entity);
}