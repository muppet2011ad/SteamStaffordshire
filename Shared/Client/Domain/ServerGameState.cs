using Townsend.SteamStaffordshire.Client.Domain.Player;

namespace Townsend.SteamStaffordshire.Client.Domain;

/// <summary>
/// Represents all game state known to the server, including private state of individual players and internal
/// information such as the deck.
/// </summary>
public sealed class ServerGameState
{
    public ServerGameState
        (int playerCount, IEnumerable<(string Name, int Size)> cities, IEnumerable<(string Name, int Size)> markets)
    {
        ArgumentNullException.ThrowIfNull(cities);
        ArgumentNullException.ThrowIfNull(markets);

        PublicGameState = new GameState(playerCount, cities, markets);
        Deck = [];
        PrivatePlayerInfo = [.. Enumerable.Range(0, playerCount).Select(_ => new PrivatePlayer())];
    }

    public ServerGameState WithGameState(Func<GameState, GameState> getNewGameState)
    {
        ArgumentNullException.ThrowIfNull(getNewGameState);

        var newGameState = getNewGameState(PublicGameState);

        if (newGameState is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewGameState));
        }

        return new(newGameState, Deck, PrivatePlayerInfo, RevisionUuid);
    }

    public ServerGameState WithDeck(Func<IReadOnlyCollection<string>, IEnumerable<string>> getNewDeck)
    {
        ArgumentNullException.ThrowIfNull(getNewDeck);

        var newDeck = getNewDeck(Deck);

        if (newDeck is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewDeck));
        }

        newDeck = newDeck.ToArray();

        if (newDeck.Contains(null))
        {
            throw new ArgumentException("Contained null", nameof(getNewDeck));
        }
        
        return new(PublicGameState, newDeck.ToArray(), PrivatePlayerInfo, RevisionUuid);
    }

    public ServerGameState WithPrivatePlayerInfo(int player, Func<PrivatePlayer, PrivatePlayer> getNewPrivatePlayerInfo)
    {
        ArgumentNullException.ThrowIfNull(getNewPrivatePlayerInfo);

        if (player < 0 || player >= PrivatePlayerInfo.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(getNewPrivatePlayerInfo));
        }

        var newPlayer = getNewPrivatePlayerInfo(PrivatePlayerInfo[player]);
        
        if (newPlayer is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewPrivatePlayerInfo));
        }

        var newPlayers = PrivatePlayerInfo.ToArray();
        newPlayers[player] = newPlayer;
        
        return new (PublicGameState, Deck, newPlayers, RevisionUuid);
    }

    internal ServerGameState WithRevisionUuid(Guid revisionUuid)
        => new (PublicGameState, Deck, PrivatePlayerInfo, revisionUuid);
    
    public readonly GameState PublicGameState;

    public readonly IReadOnlyCollection<string> Deck;

    public readonly PrivatePlayer[] PrivatePlayerInfo;

    public readonly Guid RevisionUuid;

    internal ServerGameState(GameState gameState, IReadOnlyCollection<string> deck, PrivatePlayer[] privatePlayerInfo, Guid revisionUuid)
    {
        ArgumentNullException.ThrowIfNull(gameState);
        ArgumentNullException.ThrowIfNull(deck);
        ArgumentNullException.ThrowIfNull(privatePlayerInfo);

        if (deck.Contains(null))
        {
            throw new ArgumentException("Contained null", nameof(deck));
        }

        if (privatePlayerInfo.Contains(null))
        {
            throw new ArgumentException("Contained null", nameof(privatePlayerInfo));
        }
        
        PublicGameState = gameState;
        Deck = deck;
        PrivatePlayerInfo = privatePlayerInfo.ToArray();
        RevisionUuid = revisionUuid;
    }
}