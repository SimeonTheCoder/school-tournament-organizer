using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Contracts;

public interface ITournamentService : IAddable<Tournament>, ISoftDelete<Tournament, string>, IUpdatable<Tournament>, IReadable<Tournament, string>
{
    
}