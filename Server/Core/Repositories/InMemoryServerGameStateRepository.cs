using Townsend.SteamStaffordshire.Client.Domain;
using Townsend.SteamStaffordshire.Client.Exceptions;

namespace Townsend.SteamStaffordshire.Core.Repositories;

public sealed class InMemoryServerGameStateRepository : IServerGameStateRepository
{
    public ServerGameState GetGameState(Guid gameId)
    {
        if (!_gameStates.TryGetValue(gameId, out var gameState))
        {
            throw new NoSuchGameException($"No game with ID '{gameId}'");
        }

        return gameState;
    }

    public void UpsertGameState(Guid gameId, ServerGameState? gameState)
    {
        lock (_lock)
        {
            if (gameState is null)
            {
                _gameStates.Remove(gameId);
                return;
            }

            if (_gameStates.TryGetValue(gameId, out var existing))
            {
                if (existing.RevisionUuid != gameState.RevisionUuid)
                {
                    throw new GameStateConcurrencyException($"Game with ID '{gameId}' has already been updated.");
                }
            }

            gameState = gameState.WithRevisionUuid(Guid.NewGuid());
        
            _gameStates[gameId] = gameState;   
        }
    }
    
    private readonly Dictionary<Guid, ServerGameState> _gameStates = new();
    
    private readonly Lock _lock = new();
}