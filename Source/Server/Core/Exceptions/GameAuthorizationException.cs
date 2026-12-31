namespace Townsend.SteamStaffordshire.Core.Exceptions;

public sealed class GameAuthorizationException(string message, Exception? innerException = null) 
    : Exception(message, innerException)
{
    
}