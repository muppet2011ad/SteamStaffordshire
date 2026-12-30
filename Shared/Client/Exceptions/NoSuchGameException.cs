namespace Townsend.SteamStaffordshire.Client.Exceptions;

public class NoSuchGameException(string message, Exception? innerException = null) 
    : Exception(message, innerException)
{
    
}