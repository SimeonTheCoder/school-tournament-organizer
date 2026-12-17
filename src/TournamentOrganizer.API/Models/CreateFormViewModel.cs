using System.Text.Json.Serialization;

namespace TournamentOrganizer.API.Models;

public class CreateFormViewModel
{
    [JsonPropertyName("email")]
    public string Email {get; set;} = string.Empty;

    [JsonPropertyName("firstName")]
    public string FirstName {get; set;} = string.Empty;

    [JsonPropertyName("lastName")]
    public string LastName {get; set;} = string.Empty;

    [JsonPropertyName("nickname")]
    public string? Nickname {get; set;} = string.Empty;

    [JsonPropertyName("password")]
    public string? Password {get; set;} = string.Empty;

    [JsonPropertyName("repeatPassword")]
    public string? RepeatPassword {get; set;} = string.Empty;

    [JsonPropertyName("roles")]
    public string[] Roles {get; set;} = null!;

    [JsonPropertyName("grade")]
    public int? Grade {get; set;}

    [JsonPropertyName("class")]
    public string? Class {get; set;} = string.Empty;
}