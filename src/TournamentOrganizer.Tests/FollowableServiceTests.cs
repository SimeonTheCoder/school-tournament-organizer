using Moq;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Models;
using TournamentOrganizer.Tests.Contracts.CrudTests;

namespace TournamentOrganizer.Tests;

public class FollowableServiceTests : IAddableTests, IReadableTests
{
    private MockRepository repository = new();

    private List<Followable> data = [
        new Followable()
        {
            Id = "7611dbec-c562-40ad-ac29-d50ec33e7aaa",
            FollowableType = Infrastructure.Data.Enums.FollowableType.Sport
        },
        new Followable()
        {
            Id = "811c712f-9919-4513-a530-d07b140b33ae",
            FollowableType = Infrastructure.Data.Enums.FollowableType.Tournament
        },
        new Followable()
        {
            Id = "01397c6f-03da-4565-968d-a8ce2a0bf375",
            FollowableType = Infrastructure.Data.Enums.FollowableType.Team
        },
        new Followable()
        {
            Id = "3a24c13e-fd5e-47e5-921d-07269228a258",
            FollowableType = Infrastructure.Data.Enums.FollowableType.User
        },
        new Followable()
        {
            Id = "3e781874-b250-49ef-b262-d1ed65080bba",
            FollowableType = Infrastructure.Data.Enums.FollowableType.Tournament
        }
    ];

    private IFollowableService service;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        this.service = new FollowableService(this.repository);  
    }

    [SetUp]
    public void Setup()
    {
        this.repository.Setup(data);
    }

    public async Task TestAdd()
    {
        Followable toAdd = new()
        {
            FollowableType = Infrastructure.Data.Enums.FollowableType.User
        };

        await this.service.Add(toAdd);

        Assert.AreEqual(this.data.Count + 1, (await this.service.GetAll()).Count);
    }

    [Test]
    public async Task TestGetAll()
    {
        List<Followable> entities = await this.service.GetAll();
        Assert.AreEqual(entities.Count, data.Count);
    }

    [Test]
    public async Task TestGetById()
    {
        foreach (Followable mockObj in data)
        {
            var curr = await this.service.GetById(mockObj.Id);

            Assert.AreEqual(curr.Id, mockObj.Id);
            Assert.AreEqual(curr.FollowableType, mockObj.FollowableType);
        }
    }

    [Test]
    public async Task TestGetAllByType()
    {
        List<Followable> entities = await this.service.GetAllFilterByType(Infrastructure.Data.Enums.FollowableType.User);
        Assert.AreEqual(entities.Count, data.Count(f => f.FollowableType == Infrastructure.Data.Enums.FollowableType.User));

        List<Followable> entities2 = await this.service.GetAllFilterByType(Infrastructure.Data.Enums.FollowableType.Tournament);
        Assert.AreEqual(entities2.Count, data.Count(f => f.FollowableType == Infrastructure.Data.Enums.FollowableType.Tournament));

        List<Followable> entities3 = await this.service.GetAllFilterByType(Infrastructure.Data.Enums.FollowableType.Sport);
        Assert.AreEqual(entities3.Count, data.Count(f => f.FollowableType == Infrastructure.Data.Enums.FollowableType.Sport));

        List<Followable> entities4 = await this.service.GetAllFilterByType(Infrastructure.Data.Enums.FollowableType.Team);
        Assert.AreEqual(entities4.Count, data.Count(f => f.FollowableType == Infrastructure.Data.Enums.FollowableType.Team));
    }

    [Test]
    public async Task TestAddDuplicateEntityThrowsException()
    {
        Console.WriteLine(await this.service.GetAll());

        await Assert.ThrowsAsync<AlreadyExsistsException>(async Task () => { await this.service.Add(data[0]); });
        Assert.AreEqual(this.data.Count, (await this.service.GetAll()).Count);
    }
}
