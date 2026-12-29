using Townsend.BrassBirmingham.Client.Domain.Player;

namespace Townsend.BrassBirmingham.Client.Domain;

/// <summary>
/// Represents all dynamic information about the current game state that is publicly visible to all
/// players at the table.
/// </summary>
public sealed class GameState
{
    public GameState(int playerCount, IEnumerable<(string Name, int Size)> cities, IEnumerable<string> markets)
    {
        ArgumentNullException.ThrowIfNull(cities);
        ArgumentNullException.ThrowIfNull(markets);
        
        PlayerCount = playerCount;
        Era = Era.Canal;
        Markets = markets.ToDictionary(m => m, _ => (IReadOnlyCollection<Merchant>) []);
        Cities = cities.ToDictionary(c => c.Name, c => new City(c.Size));
        Links = new List<Link>();
        GlobalMarket = new GlobalMarket();
        PlayerInfo = new PublicPlayer[PlayerCount];
        TurnOrder = new int[PlayerCount];
    }
    
    public Era Era { get; set; }

    public IReadOnlyDictionary<string, IReadOnlyCollection<Merchant>> Markets { get; }
    
    public IReadOnlyDictionary<string, City> Cities { get; }
    
    public IList<Link> Links { get; }
    
    public GlobalMarket GlobalMarket { get; }

    public int PlayerCount { get; }
    
    public IReadOnlyCollection<PublicPlayer> PlayerInfo { get; }
    
    public IReadOnlyCollection<int> TurnOrder { get; set; }

    public int DeckSize { get; set; } = 0;

    public int Turn { get; set; } = 1;
}