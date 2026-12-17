namespace TournamentOrganizer.Infrastructure.Data.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TournamentOrganizer.Infrastructure.Data.Enums;
using static TournamentOrganizer.Infrastructure.Data.Constants.SizeConstants.TournamentConstants;

public class Tournament
{
    public Tournament()
    {
        this.Id = Guid.NewGuid().ToString();
        this.AddedOn = DateTime.UtcNow;
    }

    [Key]
    public string Id {get; set;} = string.Empty;

    [Required]
    [StringLength(TournamentNameMaxLength, MinimumLength = TournamentNameMinLength)]
    public string Title {get; set;} = string.Empty;

    public string? SportId {get; set;} = string.Empty;
    [ForeignKey(nameof(SportId))]
    public virtual Sport? Sport {get; set;} = null!;

    [Required]
    public TournamentFormat TournamentFormat { get; set; }

    public DateTime? Start {get; set;} // null -> unnanounced

    public DateTime? End {get; set;} // null -> unnanounced

    public int? Capacity {get; set;} // null -> no imposed limit

    public bool IsPublic {get; set;}

    public bool IsActive {get; set;} = true;

    public string? CreatedByUserId {get; set;} = string.Empty;
    [ForeignKey(nameof(CreatedByUserId))]
    public virtual User? CreatedByUser {get; set;} = null!;

    public string? FollowableId {get; set;} = string.Empty;
    [ForeignKey(nameof(FollowableId))]
    public virtual Followable? Followable {get; set;} = null!;

    [Required]
    public DateTime AddedOn {get; set;}
}