namespace TournamentOrganizer.Core.Exceptions;

public class AlreadyExsistsException(string message = "Entity already exists!") : Exception(message)
{
    
}