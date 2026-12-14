using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Contracts.CrudOperations;

public interface ISportService : IAddable<Sport>, IReadable<Sport, string>, IRemovable<Sport, string>, ISoftDelete<Sport, string>, IUpdatable<Sport>
{
    
}