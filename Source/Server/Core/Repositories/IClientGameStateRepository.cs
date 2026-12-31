using Townsend.SteamStaffordshire.Core.Domain;
using Townsend.SteamStaffordshire.Core.Exceptions;

namespace Townsend.SteamStaffordshire.Core.Repositories;

public interface IClientGameStateRepository
{
    /// <summary>
    /// Fetches the game state visible to the player of the given number within the specified game.
    /// </summary>
    /// <exception cref="GameStateFailureException">Could not fetch the game state at this time.</exception>
    /// <exception cref="GameAuthorizationException">Caller is not authorized to access the requested game state.</exception>
    /// <exception cref="NoSuchGameException">No game with the given ID exists.</exception>
    public ClientGameState GetClientGameState(Guid gameId, int player);
}