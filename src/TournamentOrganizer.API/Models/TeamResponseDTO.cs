using System.Text.Json.Serialization;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.API.Models;

public class TeamResponseDTO
{
    public TeamResponseDTO(Team team)
    {
        this.Id = team.Id;
        this.Name = team.Name;
        this.Active = team.Active;
        this.CreatedOn = team.CreatedOn;
        this.CreatedByUserId = team.CreatedByUserId;
        this.FollowableId = team.FollowableId;
    }

    [JsonPropertyName("id")]
    public string Id {get; set;} = string.Empty;

    [JsonPropertyName("name")]
    public string Name {get; set;} = string.Empty;

    [JsonPropertyName("active")]
    public bool Active {get; set;} = true;

    [JsonPropertyName("createdOn")]
    public DateTime CreatedOn {get; set;}

    [JsonPropertyName("createdByUserId")]
    public string CreatedByUserId {get; set;} = string.Empty;

    [JsonPropertyName("followableId")]
    public string? FollowableId {get; set;} = string.Empty;
}