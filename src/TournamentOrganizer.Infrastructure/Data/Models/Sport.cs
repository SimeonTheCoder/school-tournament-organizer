using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TournamentOrganizer.Infrastructure.Data.Constants;
using TournamentOrganizer.Infrastructure.Data.Enums;

namespace TournamentOrganizer.Infrastructure.Data.Models;

using static SizeConstants.SportConstants;

public class Sport
{
    public Sport()
    {
        this.Id = Guid.NewGuid().ToString();
        this.AddedOn = DateTime.UtcNow;
    }

    [Key]
    public string Id {get; set;} = string.Empty;

    [Required]
    [StringLength(SportNameMaxLength, MinimumLength = SportNameMinLength)]
    public string Name {get; set;} = string.Empty;

    [Required]
    public ScoringType ScoringType {get; set;}

    public string? FollowableId = null!;
    [ForeignKey(nameof(FollowableId))]
    public virtual Followable? Followable {get; set;}

    public string? AddedByUserId = null!;
    [ForeignKey(nameof(AddedByUserId))]
    public virtual User? AddedByUser {get; set;}

    [Required]
    public bool Active {get; set;} = true;

    [Required]
    public DateTime AddedOn {get; set;}
}