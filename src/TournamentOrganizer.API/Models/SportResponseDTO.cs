using System.Text.Json.Serialization;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.API.Models;

public class SportResponseDTO
{
    public SportResponseDTO(Sport sport)
    {
        this.Id = sport.Id;
        this.Name = sport.Name;
        this.ScoringType = sport.ScoringType.ToString();
        this.FollowableId = sport.FollowableId;
        this.AddedByUserId = sport.AddedByUserId;
        this.AddedOn = sport.AddedOn;
        this.Active = sport.Active;
    }

    [JsonPropertyName("id")]
    public string Id {get; set;} = string.Empty;

    [JsonPropertyName("name")]
    public string Name {get; set;} = string.Empty;

    [JsonPropertyName("scoringType")]
    public string ScoringType {get; set;} = string.Empty;

    [JsonPropertyName("followableId")]
    public string? FollowableId = null!;

    [JsonPropertyName("addedByUserId")]
    public string? AddedByUserId = null!;

    [JsonPropertyName("addedOn")]
    public DateTime AddedOn {get; set;}

    [JsonPropertyName("active")]
    public bool Active {get; set;}
}