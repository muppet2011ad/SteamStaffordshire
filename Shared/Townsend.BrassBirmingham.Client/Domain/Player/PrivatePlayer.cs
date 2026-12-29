namespace Townsend.BrassBirmingham.Client.Domain.Player;

/// <summary>
/// All elements of a player's state that are not considered public information
/// </summary>
public sealed class PrivatePlayer
{
    public IList<string> Hand { get; set; } =  new List<string>();
}