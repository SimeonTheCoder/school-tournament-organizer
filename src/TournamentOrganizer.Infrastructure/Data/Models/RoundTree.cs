using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TournamentOrganizer.Infrastructure.Data.Models;

public class RoundTree
{
    [Key]
    public int Id {get; set;}

    public string? TournamentId {get; set;} = string.Empty;
    [ForeignKey(nameof(TournamentId))]
    public virtual Tournament? Tournament {get; set;} = null!;

    public int? RoundId {get; set;}
    [ForeignKey(nameof(RoundId))]
    public virtual Round? Round {get; set;} = null!;

    public int? ParentRoundId {get; set;}
    [ForeignKey(nameof(ParentRoundId))]
    public virtual Round? Parent {get; set;} = null!;
}