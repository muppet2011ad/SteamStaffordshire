using Townsend.SteamStaffordshire.Core.Domain;

namespace Townsend.SteamStaffordshire.Core.Repositories;

public sealed class ClientGameStateRepository(IServerGameStateRepository serverGameStateRepository) 
    : IClientGameStateRepository
{
    public ClientGameState GetClientGameState(Guid gameId, int player)
    {
        var gameState = _serverGameStateRepository.GetGameState(gameId);

        if (player < 0 || player >= gameState.PrivatePlayerInfo.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(player));
        }
        
        return new ClientGameState
            (gameState.PublicGameState, gameState.PrivatePlayerInfo[player], gameState.Deck.Count);
    }
    
    private readonly IServerGameStateRepository _serverGameStateRepository = 
        serverGameStateRepository ?? throw new ArgumentNullException(nameof(serverGameStateRepository));
}