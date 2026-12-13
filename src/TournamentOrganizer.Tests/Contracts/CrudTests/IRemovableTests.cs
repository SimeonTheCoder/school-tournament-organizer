namespace TournamentOrganizer.Tests.Contracts.CrudTests;

public interface IRemovableTests
{
    public Task TestRemove();
    public Task TestRemoveMissing();
    public Task TestRemoveById();
    public Task TestRemoveByIdMissing();
}