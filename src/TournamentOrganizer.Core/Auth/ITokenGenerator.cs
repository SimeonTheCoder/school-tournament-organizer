namespace TournamentOrganizer.Core.Auth;

public interface ITokenGenerator
{
    string Create(string id, string email, List<string> roles);
}