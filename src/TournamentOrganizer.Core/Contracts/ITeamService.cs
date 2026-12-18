using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Contracts;

public interface ITeamService : IReadable<Team, string>, IAddable<Team>, ISoftDelete<Team, string>, IUpdatable<Team>
{
    
}