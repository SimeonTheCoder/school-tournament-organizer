namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface IAddable<T>
{
    public Task Add(T entity);
}