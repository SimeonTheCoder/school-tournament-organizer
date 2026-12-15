using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

using static TournamentOrganizer.Infrastructure.Data.Constants.SizeConstants.UserConstants;

namespace TournamentOrganizer.Infrastructure.Data.Models;

public class User : IdentityUser
{
    [Required]
    public bool Active { get; set; } = true;

    [Required]
    [StringLength(maximumLength: MaxNameLength)]
    public string FirstName {get; set;} = string.Empty;

    [Required]
    [StringLength(maximumLength: MaxNameLength)]
    public string LastName {get; set;} = string.Empty;

    [StringLength(maximumLength: MaxNameLength)]
    public string? Nickname {get; set;} = string.Empty;

    public int? Grade {get; set;}

    [StringLength(maximumLength: MaxNameLength)]
    public string? Class { get; set; } = string.Empty;

    public bool Public {get; set;} = false;

    public string? FollowableId { get; set; } = string.Empty;
    [ForeignKey(nameof(FollowableId))]
    public virtual Followable? Followable { get; set; } = null!;

    [Required]
    public DateTime CreationDate {get; set;}
}
