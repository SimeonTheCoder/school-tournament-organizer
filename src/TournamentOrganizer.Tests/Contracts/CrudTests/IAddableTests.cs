namespace TournamentOrganizer.Tests.Contracts.CrudTests;

public interface IAddableTests
{
    public Task TestAdd();
    public Task TestAddDuplicateEntityThrowsException();
}