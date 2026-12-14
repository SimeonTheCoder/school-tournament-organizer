namespace TournamentOrganizer.Core.Contracts;

public interface IAuthService
{
    public Task<string> Login(string email, string password);
}