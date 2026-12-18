using System.Text.Json.Serialization;

namespace TournamentOrganizer.API.Models;

public class TeamFormViewModel
{
    [JsonPropertyName("name")]
    public string Name {get; set;} = string.Empty;
}