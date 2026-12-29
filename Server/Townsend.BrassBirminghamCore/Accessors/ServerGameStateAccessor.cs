using Townsend.BrassBirminghamCore.Domain;

namespace Townsend.BrassBirminghamCore.Accessors;

public sealed class ServerGameStateAccessor(ServerGameState serverGameState) : IServerGameStateAccessor
{
    public void WithGameState(Func<ServerGameState, ServerGameState> transaction)
    {
        lock (_lock)
        {
            _serverGameState = transaction(_serverGameState.DeepCopy());
        }
    }

    public void WithGameState(Action<ServerGameState> action)
    {
        WithGameState(s =>
        {
            action(s.DeepCopy());
            return s;
        });
    }

    private ServerGameState _serverGameState = serverGameState 
                                               ?? throw new ArgumentNullException(nameof(serverGameState));
    
    private readonly Lock _lock = new ();
}