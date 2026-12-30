namespace Townsend.SteamStaffordshire.Client.Exceptions;

public sealed class GameStateConcurrencyException(string message, Exception? innerException = null) 
    : Exception(message, innerException)
{
    
}