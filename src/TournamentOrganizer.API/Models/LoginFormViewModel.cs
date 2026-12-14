using System.Text.Json.Serialization;

namespace TournamentOrganizer.API.Models;

public class LoginFormViewModel
{
    [JsonPropertyName("email")]
    public string Email {get; set;} = string.Empty;

    [JsonPropertyName("password")]
    public string Password {get; set;} = string.Empty;
}