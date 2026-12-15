using Moq;
using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Core.Services;
using TournamentOrganizer.Infrastructure.Data.Models;
using TournamentOrganizer.Tests.Contracts.CrudTests;

public class SportServiceTests : IAddableTests, IRemovableTests, IReadableTests
{
    private MockRepository repository = new();

    private List<Sport> data = MockGenerator.GenerateMockList<Sport>(10);

    private ISportService service;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        service = new SportService(repository);
    }

    [SetUp]
    public void SetUp()
    {
        repository.Setup(data);
    }

    [Test]
    public async Task TestAdd()
    {
        int startCount = (await service.GetAll()).Count;

        Sport mockSport = MockGenerator.GenerateMockObject<Sport>();
        await service.Add(mockSport);

        Assert.AreEqual(startCount + 1, (await service.GetAll()).Count);
        
        List<Sport> objects = await service.GetAll();

        Assert.That(objects.Any(o => o.Id == mockSport.Id && o.Name == mockSport.Name && o.AddedOn == mockSport.AddedOn));
    }

    [Test]
    public async Task TestAddDuplicateEntityThrowsException()
    {
        int startCount = (await service.GetAll()).Count;

        Sport mockSport = data[0];

        await Assert.ThrowsAsync<AlreadyExsistsException>(async Task () => { await service.Add(mockSport); });
        Assert.AreEqual(startCount, (await service.GetAll()).Count);
    }

    [Test]
    public async Task TestGetAll()
    {
        Assert.AreEqual(data.Count, (await service.GetAll()).Count);
    }

    [Test]
    public async Task TestGetById()
    {
        Sport sport = data[0];

        Sport returned = await service.GetById(sport.Id);

        Assert.That(
            sport.Id == returned.Id &&
            sport.Name == returned.Name &&
            sport.AddedOn == returned.AddedOn
        );
    }

    [Test]
    public async Task TestRemove()
    {
        int startCount = (await service.GetAll()).Count;
        await service.Remove(data[5]);

        Assert.AreEqual(startCount - 1, (await service.GetAll()).Count);
        Assert.That(!(await service.GetAll()).Any(o => o.Id == data[5].Id));
    }

    [Test]
    public async Task TestRemoveById()
    {
        int startCount = (await service.GetAll()).Count;
        await service.RemoveById(data[5].Id);

        Assert.AreEqual(startCount - 1, (await service.GetAll()).Count);
        Assert.IsFalse((await service.GetAll()).Any(o => o.Id == data[5].Id));
    }

    [Test]
    public async Task TestRemoveByIdMissing()
    {
        int startCount = (await service.GetAll()).Count;

        string id = Guid.NewGuid().ToString();

        await Assert.ThrowsAsync<NotFoundException>(async Task () => {await service.RemoveById(id);});
        Assert.AreEqual(startCount, (await service.GetAll()).Count);
    }

    [Test]
    public async Task TestRemoveMissing()
    {
        int startCount = (await service.GetAll()).Count;

        Sport sport = MockGenerator.GenerateMockObject<Sport>();

        await Assert.ThrowsAsync<NotFoundException>(async Task () => {await service.Remove(sport);});
        Assert.AreEqual(startCount, (await service.GetAll()).Count);
    }
}