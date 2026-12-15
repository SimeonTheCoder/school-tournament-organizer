using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Contracts;

public interface IUserService : ISoftDelete<User, string>, IUpdatable<User>, IReadable<User, string>
{
    public Task AddRole(User user, string newRole);

    public Task RemoveRole(User user, string role);

    public Task<List<string>> GetRoles(User user);

    public Task<User> GetByEmail(string email);

    public string Username(User user);

    public Task Add(User entity, string password);

    public Task<User> GetByUsername(string username);
}