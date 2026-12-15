namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface IReadable<T, IdType>
{
    public Task<List<T>> GetAll(bool includeDisabled = false);
    public Task<T> GetById(IdType id, bool includeDisabled = false);
}