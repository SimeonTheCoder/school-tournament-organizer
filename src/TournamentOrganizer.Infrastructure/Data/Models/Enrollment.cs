using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TournamentOrganizer.Infrastructure.Data.Models;

public class Enrollment
{
    [Key]
    public int Id {get; set;} //for optimised querying

    public string? UserId {get; set;} = string.Empty;
    [ForeignKey(nameof(UserId))]
    public virtual User? User {get; set;} = null!;

    public string? TeamId {get; set;} = string.Empty;
    [ForeignKey(nameof(TeamId))]
    public virtual Team? Team {get; set;} = null!;

    public string? TournamentId {get; set;} = string.Empty;
    [ForeignKey(nameof(TournamentId))]
    public virtual Tournament? Tournament {get; set;} = null!;

    [Required]
    public DateTime On {get; set;}

    [Required]
    public bool Active {get; set;} = true;
}