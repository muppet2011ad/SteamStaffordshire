using System.Collections.Immutable;

namespace Townsend.SteamStaffordshire.Client.Domain;

/// <summary>
/// Represents a buildable location on the map
/// </summary>
/// <param name="size">Number of slots in the location</param>
public sealed class City(int size)
{
    public City WithBuildings(Func<ImmutableArray<Building?>, IEnumerable<Building?>> getNewBuildings)
    {
        ArgumentNullException.ThrowIfNull(getNewBuildings);
        
        var newBuildings =  getNewBuildings(Buildings);

        if (newBuildings is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewBuildings));
        }

        newBuildings = newBuildings.ToArray();

        if (newBuildings.Count() != Buildings.Length)
        {
            throw new ArgumentException("Changed number of slots in city", nameof(getNewBuildings));
        }

        return new([.. newBuildings]);
    }

    private City(ImmutableArray<Building?> buildings) : this(buildings.Length)
    {
        Buildings = [.. buildings];
    }
    
    public readonly ImmutableArray<Building?> Buildings = [.. Enumerable.Range(0, size).Select(Building? (_) => null)];
}