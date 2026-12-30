using Townsend.SteamStaffordshire.Client.Domain.Player;

namespace Townsend.SteamStaffordshire.Client.Domain;

/// <summary>
/// Represents all dynamic information about the current game state that is publicly visible to all
/// players at the table.
/// </summary>
public sealed class GameState
{
    public GameState(int playerCount, IEnumerable<(string Name, int Size)> cities, IEnumerable<(string Name, int Size)> markets)
    {
        ArgumentNullException.ThrowIfNull(cities);
        ArgumentNullException.ThrowIfNull(markets);
        
        Era = Era.Canal;
        Markets = markets.ToDictionary(m => m.Name, m => new Market(m.Size));
        Cities = cities.ToDictionary(c => c.Name, c => new City(c.Size));
        Links = new List<Link>();
        GlobalMarket = new GlobalMarket();
        PlayerInfo = [.. Enumerable.Range(0, playerCount).Select(_ => new PublicPlayer())];
        TurnOrder = new int[playerCount];
        Turn = 1;
        ActivePlayer = 0;
        CurrentAction = 0;
    }

    public GameState WithEra(Era era)
    {
        if (!Enum.IsDefined(era))
        {
            throw new ArgumentOutOfRangeException(nameof(era));
        }
        
        return new (era, Cities, Markets, Links, GlobalMarket, PlayerInfo, TurnOrder, Turn, ActivePlayer, CurrentAction);
    }

    public GameState WithMarkets(Func<IReadOnlyDictionary<string, Market>, IDictionary<string, Market>> getNewMarkets)
    {
        ArgumentNullException.ThrowIfNull(getNewMarkets);

        var newMarkets = getNewMarkets(Markets);

        if (newMarkets is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewMarkets));
        }

        if (newMarkets.Values.Contains(null!))
        {
            throw new ArgumentException("Contained null", nameof(getNewMarkets));
        }

        if (!(newMarkets.Keys.Count == Markets.Keys.Count() && newMarkets.Keys.SequenceEqual(Markets.Keys)))
        {
            throw new ArgumentException("Added or removed markets", nameof(getNewMarkets));
        }
        
        return new (Era, Cities, newMarkets.ToDictionary(), Links, GlobalMarket, PlayerInfo, TurnOrder, Turn, ActivePlayer, CurrentAction);
    }

    public GameState WithMarket(string market, Func<Market, Market> getNewMarket)
    {
        ArgumentNullException.ThrowIfNull(market);
        ArgumentNullException.ThrowIfNull(getNewMarket);

        return WithMarkets(markets =>
        {
            if (!Markets.TryGetValue(market, out var oldMarket))
            {
                throw new ArgumentException("Market not found", nameof(getNewMarket));
            }

            var newMarket = getNewMarket(oldMarket);

            if (newMarket is null)
            {
                throw new ArgumentException("Returned null", nameof(getNewMarket));
            }

            var newMarkets = markets.ToDictionary();

            newMarkets[market] = newMarket;

            return newMarkets;
        });
    }
    
    public GameState WithCities(Func<IReadOnlyDictionary<string, City>, IDictionary<string, City>> getNewCities)
    {
        ArgumentNullException.ThrowIfNull(getNewCities);

        var newCities = getNewCities(Cities);

        if (newCities is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewCities));
        }

        if (newCities.Values.Contains(null!))
        {
            throw new ArgumentException("Contained null", nameof(getNewCities));
        }
        
        if (!(newCities.Keys.Count == Markets.Keys.Count() && newCities.Keys.SequenceEqual(Markets.Keys)))
        {
            throw new ArgumentException("Added or removed cities", nameof(getNewCities));
        }
        
        return new (Era, newCities.ToDictionary(), Markets, Links, GlobalMarket, PlayerInfo, TurnOrder, Turn, ActivePlayer, CurrentAction);
    }
    
    public GameState WithCity(string city, Func<City, City> getNewCity)
    {
        ArgumentNullException.ThrowIfNull(city);
        ArgumentNullException.ThrowIfNull(getNewCity);

        return WithCities(markets =>
        {
            if (!Cities.TryGetValue(city, out var oldCity))
            {
                throw new ArgumentException("City not found", nameof(getNewCity));
            }

            var newCity = getNewCity(oldCity);

            if (newCity is null)
            {
                throw new ArgumentException("Returned null", nameof(getNewCity));
            }

            var newCities = markets.ToDictionary();

            newCities[city] = newCity;

            return newCities;
        });
    }

    public GameState WithLinks(Func<IReadOnlyCollection<Link>, IEnumerable<Link>> getNewLinks)
    {
        ArgumentNullException.ThrowIfNull(getNewLinks);
        
        var newLinks = getNewLinks(Links);

        if (newLinks is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewLinks));
        }

        newLinks = newLinks.ToArray();

        if (newLinks.Contains(null))
        {
            throw new ArgumentException("Contained null", nameof(getNewLinks));
        }
        
        return new (Era, Cities, Markets, newLinks.ToArray(), GlobalMarket, PlayerInfo, TurnOrder, Turn, ActivePlayer, CurrentAction);
    }

    public GameState WithGlobalMarket(Func<GlobalMarket, GlobalMarket> getNewGlobalMarket)
    {
        ArgumentNullException.ThrowIfNull(getNewGlobalMarket);
        
        var newGlobalMarket = getNewGlobalMarket(GlobalMarket);

        if (newGlobalMarket is null)
        {
            throw new ArgumentNullException(nameof(getNewGlobalMarket));
        }
        
        return new (Era, Cities, Markets, Links, newGlobalMarket, PlayerInfo, TurnOrder, Turn, ActivePlayer, CurrentAction);
    }

    public GameState WithPlayerInfo(int player, Func<PublicPlayer, PublicPlayer> getNewPlayer)
    {
        ArgumentNullException.ThrowIfNull(getNewPlayer);

        if (player < 0 || player >= PlayerInfo.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(getNewPlayer));
        }

        var newPlayer = getNewPlayer(PlayerInfo[player]);
        
        if (newPlayer is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewPlayer));
        }

        var newPlayers = PlayerInfo.ToArray();
        newPlayers[player] = newPlayer;
        
        return new (Era, Cities, Markets, Links, GlobalMarket, newPlayers, TurnOrder, Turn, ActivePlayer, CurrentAction);
    }

    public GameState WithTurnOrder(IEnumerable<int> turnOrder)
    {
        ArgumentNullException.ThrowIfNull(turnOrder);

        turnOrder = turnOrder.ToArray();

        if (turnOrder.Count() != PlayerInfo.Length)
        {
            throw new ArgumentException("Must include all players", nameof(turnOrder));
        }

        return new(Era, Cities, Markets, Links, GlobalMarket, PlayerInfo, turnOrder.ToArray(), Turn, ActivePlayer, CurrentAction);
    }

    public GameState WithTurn(int turn)
        => new(Era, Cities, Markets, Links, GlobalMarket, PlayerInfo, TurnOrder, turn, ActivePlayer, CurrentAction);
    
    public GameState WithActivePlayer(int activePlayer)
        => new(Era, Cities, Markets, Links, GlobalMarket, PlayerInfo, TurnOrder, Turn, activePlayer, CurrentAction);
    
    public GameState WithCurrentAction(int currentAction)
        => new(Era, Cities, Markets, Links, GlobalMarket, PlayerInfo, TurnOrder, Turn, ActivePlayer, currentAction);

    public readonly Era Era;

    public readonly IReadOnlyDictionary<string, Market> Markets;

    public readonly IReadOnlyDictionary<string, City> Cities;

    public readonly IReadOnlyCollection<Link> Links;

    public readonly GlobalMarket GlobalMarket;

    public readonly PublicPlayer[] PlayerInfo;

    public readonly int[] TurnOrder;

    public readonly int Turn;

    public readonly int ActivePlayer;

    public readonly int CurrentAction;

    private GameState(Era era,
                      IReadOnlyDictionary<string, City> cities, 
                      IReadOnlyDictionary<string, Market> markets, 
                      IReadOnlyCollection<Link> links, 
                      GlobalMarket globalMarket,
                      PublicPlayer[] playerInfo, 
                      int[] turnOrder, 
                      int turn,
                      int activePlayer,
                      int currentAction)
    {
        if (!Enum.IsDefined(era))
        {
            throw new ArgumentOutOfRangeException(nameof(era));
        }
        
        ArgumentNullException.ThrowIfNull(cities);
        ArgumentNullException.ThrowIfNull(markets);
        ArgumentNullException.ThrowIfNull(links);
        ArgumentNullException.ThrowIfNull(globalMarket);
        ArgumentNullException.ThrowIfNull(playerInfo);
        ArgumentNullException.ThrowIfNull(turnOrder);
        
        Era = era;
        Cities = cities;
        Markets = markets;
        Links = links;
        GlobalMarket = globalMarket;
        PlayerInfo = playerInfo;
        TurnOrder = turnOrder;
        Turn = turn;
        ActivePlayer = activePlayer;
        CurrentAction = currentAction;
    }
}