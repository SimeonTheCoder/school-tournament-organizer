namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface IReadable<T, IdType>
{
    public Task<List<T>> GetAll();
    public Task<T> GetById(IdType id);
}