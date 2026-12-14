using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Contracts;

public interface IUserService : IAddable<User>, ISoftDelete<User, string>, IUpdatable<User>, IReadable<User, string>
{
    public Task AddRole(User user, string newRole);

    public Task RemoveRole(User user, string role);

    public Task<List<string>> GetRoles(User user);

    public Task<User> GetByEmail(string email);
}