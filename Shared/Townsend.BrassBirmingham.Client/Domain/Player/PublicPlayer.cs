namespace Townsend.BrassBirmingham.Client.Domain.Player;

/// <summary>
/// All elements of a player's state that are considered public information
/// </summary>
public sealed class PublicPlayer(int money)
{
    public int Money { get; set; } = money;

    public int Spent { get; set; } = 0;

    public readonly IDictionary<Building.BuildingType, int> BuiltOrDeveloped = 
        Enum.GetValues<Building.BuildingType>().ToDictionary(k => k, _ => 0);
}