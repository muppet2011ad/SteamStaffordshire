namespace Townsend.SteamStaffordshire.Client.Exceptions;

public sealed class GameStateFailureException(string message, Exception? innerException = null) 
    : Exception(message, innerException)
{
    
}