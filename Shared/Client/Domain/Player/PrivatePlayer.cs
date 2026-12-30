namespace Townsend.SteamStaffordshire.Client.Domain.Player;

/// <summary>
/// All elements of a player's state that are not considered public information
/// </summary>
public sealed class PrivatePlayer()
{
    public PrivatePlayer WithHand(Func<IReadOnlyCollection<string>, IEnumerable<string>> getNewHand)
    {
        ArgumentNullException.ThrowIfNull(getNewHand);
        
        var newHand = getNewHand(Hand);

        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (newHand is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewHand));
        }

        newHand = newHand.ToArray();

        if (newHand.Contains(null))
        {
            throw new ArgumentException("Returned hand containing null", nameof(getNewHand));
        }

        return new PrivatePlayer(newHand.ToArray());
    }
    
    private PrivatePlayer(IReadOnlyCollection<string> hand) : this()
    {
        ArgumentNullException.ThrowIfNull(hand);
        Hand = hand;
    }
    
    public readonly IReadOnlyCollection<string> Hand = [];
}