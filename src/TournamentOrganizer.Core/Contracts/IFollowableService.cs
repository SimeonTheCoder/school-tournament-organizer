using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Infrastructure.Data.Enums;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Contracts;

public interface IFollowableService : IReadable<Followable, string>, IAddable<Followable>
{
    public Task<List<Followable>> GetAllFilterByType(FollowableType type);
}