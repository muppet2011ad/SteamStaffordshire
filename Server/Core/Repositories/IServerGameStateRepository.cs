using Townsend.SteamStaffordshire.Client.Domain;
using Townsend.SteamStaffordshire.Client.Exceptions;

namespace Townsend.SteamStaffordshire.Core.Repositories;

public interface IServerGameStateRepository
{
    /// <exception cref="GameStateFailureException">Failed to get the game state at this time</exception>
    /// <exception cref="NoSuchGameException">No game exists with this ID</exception>
    public ServerGameState GetGameState(Guid gameId);

    /// <exception cref="GameStateFailureException">Failed to upsert the game state at this time</exception>
    /// <exception cref="GameStateConcurrencyException">
    /// Mismatched revision UUIDs with what is stored. Another concurrent caller modified the game.
    /// Retry your entire operation.</exception>
    public void UpsertGameState(Guid gameId, ServerGameState? gameState);
}