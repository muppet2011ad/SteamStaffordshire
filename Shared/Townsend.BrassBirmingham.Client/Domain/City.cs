namespace Townsend.BrassBirmingham.Client.Domain;

/// <summary>
/// Represents a buildable location on the map
/// </summary>
/// <param name="size">Number of slots in the location</param>
public sealed class City(int size)
{
    public ICollection<Building?> Buildings { get; } = new Building?[size];
}