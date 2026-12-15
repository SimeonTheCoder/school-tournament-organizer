namespace TournamentOrganizer.Core.Exceptions;

public class NotFoundException(string message = "Entity not found!") : Exception(message)
{
    
}