namespace Townsend.SteamStaffordshire.Core.Exceptions;

public sealed class GameStateConcurrencyException(string message, Exception? innerException = null) 
    : Exception(message, innerException)
{
    
}