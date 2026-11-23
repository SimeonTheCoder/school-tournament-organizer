using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TournamentOrganizer.Infrastructure.Data.Models;

using static TournamentOrganizer.Infrastructure.Data.Constants.SizeConstants.RoundConstants;

public class Round
{
    [Key]
    public int Id {get; set;} //fast iteration

    public string? TournamentId {get; set;} = string.Empty;
    [ForeignKey(nameof(TournamentId))]
    public virtual Tournament? Tournament {get; set;} = null!;

    public string? Team1Id {get; set;} = string.Empty;
    [ForeignKey(nameof(Team1Id))]
    public virtual Team? Team1 {get; set;} = null!;

    public string? Team2Id {get; set;} = string.Empty;
    [ForeignKey(nameof(Team2Id))]
    public virtual Team? Team2 {get; set;} = null!;

    [Required]
    public OutcomeType Outcome {get; set;}

    [Required]
    [StringLength(RoundResultMaxLength)]
    public string ResultString {get; set;} = string.Empty;

    public DateTime? PlayedOn {get; set;}
    public DateTime? ScheduledOn {get; set;}
}