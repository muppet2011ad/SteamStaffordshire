using System.Text.Json;
using System.Text.Json.Serialization;
using Townsend.BrassBirmingham.Client.Domain;
using Townsend.BrassBirmingham.Client.Domain.Player;

namespace Townsend.BrassBirminghamCore.Domain;

/// <summary>
/// Represents all game state known to the server, including private state of individual players and internal
/// information such as the deck.
/// </summary>
public sealed class ServerGameState(GameState gameState, int playerCount)
{
    public GameState PublicGameState { get; } = gameState ?? throw new ArgumentNullException(nameof(gameState));

    public IList<string> Deck { get; } = new List<string>();
    
    public IReadOnlyCollection<PrivatePlayer> PrivatePlayerInfo { get; } = new PrivatePlayer[playerCount];

    public ServerGameState DeepCopy()
    {
        var serialised = JsonSerializer.Serialize(PublicGameState, new JsonSerializerOptions
        {
            IncludeFields = true,
            Converters =
            {
                new JsonStringEnumConverter()
            }
        });
        return JsonSerializer.Deserialize<ServerGameState>(serialised)!;
    }
}