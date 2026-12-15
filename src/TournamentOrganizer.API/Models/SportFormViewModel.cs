using System.Text.Json.Serialization;

namespace TournamentOrganizer.API.Controllers.Models;

public class SportFormViewModel
{

    [JsonPropertyName("name")]
    public string Name {get; set;} = string.Empty;

    [JsonPropertyName("scoringType")]
    public string ScoringType {get; set;} = string.Empty;
}