namespace TournamentOrganizer.Tests.Contracts.CrudTests;

public interface ISoftDeleteTests
{
    public Task TestDisable();
    public Task TestDisableMissing();
    public Task TestDisableById();
    public Task TestDisableByIdMissing();
}