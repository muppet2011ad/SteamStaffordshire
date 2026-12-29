using Townsend.BrassBirminghamCore.Domain;

namespace Townsend.BrassBirminghamCore.Accessors;

public interface IServerGameStateAccessor
{
    /// <summary>
    /// Performs an operation on the server's game state. The provided value is the current game state, and
    /// the game state returned by the provided func will be set as the new game state.
    /// </summary>
    /// <remarks>Atomic and thread-safe</remarks>
    public void WithGameState(Func<ServerGameState, ServerGameState> transaction);

    /// <summary>
    /// Perform an operation using the server's game state, but without making changes to the stored state.
    /// </summary>
    /// <remarks>Thread-safe</remarks>
    public void WithGameState(Action<ServerGameState> action);
}