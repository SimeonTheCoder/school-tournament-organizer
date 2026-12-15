using System.Text.Json.Serialization;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.API.Models;

public class UserResponseDTO
{
    public UserResponseDTO(User user)
    {
        this.Id = user.Id;
        this.Username = user.UserName!;
        this.FirstName = user.FirstName;
        this.LastName = user.LastName;
        this.Nickname = user.Nickname!;
        this.Class = user.Class;
        this.Grade = user.Grade;
        this.CreatedOn = user.CreationDate;
        this.Active = user.Active;
        this.Email = user.Email!;
    }

    [JsonPropertyName("id")]
    public string Id {get; set;} = string.Empty;

    [JsonPropertyName("username")]
    public string Username {get; set;} = string.Empty;

    [JsonPropertyName("email")]
    public string Email {get; set;} = string.Empty;

    [JsonPropertyName("firstName")]
    public string FirstName {get; set;} = string.Empty;

    [JsonPropertyName("lastName")]
    public string LastName {get; set;} = string.Empty;

    [JsonPropertyName("nickname")]
    public string Nickname {get; set;} = string.Empty;

    [JsonPropertyName("createdOn")]
    public DateTime CreatedOn {get; set;}

    [JsonPropertyName("roles")]
    public string[] Roles {get; set;} = null!;

    [JsonPropertyName("grade")]
    public int? Grade {get; set;}

    [JsonPropertyName("class")]
    public string? Class {get; set;}

    [JsonPropertyName("active")]
    public bool Active {get; set;}
}