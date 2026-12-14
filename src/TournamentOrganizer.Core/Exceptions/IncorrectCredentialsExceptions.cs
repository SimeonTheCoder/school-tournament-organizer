namespace TournamentOrganizer.Core.Exceptions;

public class IncorrectCredentialsException(string message = "Wrong email or password!") : Exception(message)
{
    
}