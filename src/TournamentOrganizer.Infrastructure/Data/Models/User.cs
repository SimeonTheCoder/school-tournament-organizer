using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TournamentOrganizer.Infrastructure.Data.Models;

public class User : IdentityUser
{
    [Required]
    public bool Active { get; set; } = true;

    [Required]
    public string FirstName {get; set;} = string.Empty;

    [Required]
    public string LastName {get; set;} = string.Empty;

    public string? Nickname {get; set;} = string.Empty;

    public int? Grade {get; set;}

    public string? Class { get; set; } = string.Empty;

    public bool Public {get; set;} = false;

    public string? FollowableId { get; set; } = string.Empty;
    [ForeignKey(nameof(FollowableId))]
    public virtual Followable? Followable { get; set; } = null!;
}
