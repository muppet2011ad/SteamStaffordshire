namespace Townsend.SteamStaffordshire.Core.Exceptions;

public class NoSuchGameException(string message, Exception? innerException = null) 
    : Exception(message, innerException)
{
    
}