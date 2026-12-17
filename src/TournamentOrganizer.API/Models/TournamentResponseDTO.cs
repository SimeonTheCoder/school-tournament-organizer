using System.Text.Json.Serialization;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.API.Models;

public class TournamentResponseDTO
{
    public TournamentResponseDTO(Tournament tournament)
    {
        Id = tournament.Id;;
        Title = tournament.Title;
        SportId = tournament.SportId;
        TournamentFormat = tournament.TournamentFormat.ToString();
        Start = tournament.Start;
        End = tournament.End;
        Capacity = tournament.Capacity;
        IsPublic = tournament.IsPublic;
        IsActive = tournament.IsActive;
        CreatedByUserId = tournament.CreatedByUserId;
        FollowableId = tournament.FollowableId;
    }

    [JsonPropertyName("id")]
    public string Id {get; set;} = string.Empty;

    [JsonPropertyName("title")]
    public string Title {get; set;} = string.Empty;

    [JsonPropertyName("sportId")]
    public string? SportId {get; set;} = string.Empty;

    [JsonPropertyName("tournamentFormat")]
    public string TournamentFormat { get; set; } = string.Empty;

    [JsonPropertyName("start")]
    public DateTime? Start {get; set;}

    [JsonPropertyName("end")]
    public DateTime? End {get; set;}

    [JsonPropertyName("capacity")]
    public int? Capacity {get; set;}

    [JsonPropertyName("public")]
    public bool IsPublic {get; set;}

    [JsonPropertyName("active")]
    public bool IsActive {get; set;}

    [JsonPropertyName("createdByUserId")]
    public string? CreatedByUserId {get; set;} = string.Empty;

    [JsonPropertyName("followbleId")]
    public string? FollowableId {get; set;} = string.Empty;
}