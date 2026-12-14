using System.Text.Json.Serialization;

namespace TournamentOrganizer.Seeding.Models;

public class UserDTO
{
    [JsonPropertyName("email")]
    public string Email {get; set;} = string.Empty;

    [JsonPropertyName("active")]
    public bool Active { get; set; } = true;

    [JsonPropertyName("firstName")]
    public string FirstName {get; set;} = string.Empty;

    [JsonPropertyName("lastName")]
    public string LastName {get; set;} = string.Empty;

    [JsonPropertyName("nickname")]
    public string? Nickname {get; set;} = string.Empty;

    [JsonPropertyName("grade")]
    public int? Grade {get; set;}

    [JsonPropertyName("class")]
    public string? Class { get; set; } = string.Empty;

    [JsonPropertyName("public")]
    public bool Public {get; set;} = false;

    [JsonPropertyName("password")]
    public string Password {get; set;} = string.Empty;

    [JsonPropertyName("role")]
    public string Role {get; set;} = string.Empty;
}