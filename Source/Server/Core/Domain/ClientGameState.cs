using Townsend.SteamStaffordshire.Core.Domain.Player;

namespace Townsend.SteamStaffordshire.Core.Domain;

public sealed class ClientGameState(GameState gameState, PrivatePlayer privatePlayerInfo, int deckSize)
{
    public readonly GameState GameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
    
    public readonly PrivatePlayer PrivatePlayerInfo = privatePlayerInfo
                                                      ?? throw new ArgumentNullException(nameof(privatePlayerInfo));

    public readonly int DeckSize = deckSize;
}