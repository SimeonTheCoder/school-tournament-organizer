namespace TournamentOrganizer.Tests.Contracts.CrudTests;

public interface IUpdatableTests
{
    public Task TestUpdate();
    public Task TestUpdateMissing();
}