using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Contracts;

public interface IUserService : IAddable<User>, ISoftDelete<User, string>, IUpdatable<User>, IReadable<User, string>
{
    public Task ChangeRole(User user, string newRole);
}