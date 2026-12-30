using Townsend.SteamStaffordshire.Client.Domain.Player;

namespace Townsend.SteamStaffordshire.Client.Domain;

public sealed class ClientGameState(ServerGameState gameState, int player)
{
    public GameState GameState { get; } = gameState?.PublicGameState 
                                          ??  throw new ArgumentNullException(nameof(gameState));
    
    public PrivatePlayer PrivatePlayerInfo { get; } = gameState?.PrivatePlayerInfo[player] 
                                                      ?? throw new ArgumentNullException(nameof(gameState));

    public int DeckSize { get; } = gameState?.Deck.Count ?? throw new ArgumentNullException(nameof(gameState));
}