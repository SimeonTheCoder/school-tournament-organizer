using System.Text.Json.Serialization;

namespace TournamentOrganizer.API.Models;

public class TournamentFormViewModel
{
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
}