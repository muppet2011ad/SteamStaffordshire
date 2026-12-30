namespace Townsend.SteamStaffordshire.Client.Domain;

/// <summary>
/// Represents a buildable location on the map
/// </summary>
/// <param name="size">Number of slots in the location</param>
public sealed class City(int size)
{
    public City WithBuildings(Func<Building?[], Building?[]> getNewBuildings)
    {
        ArgumentNullException.ThrowIfNull(getNewBuildings);
        
        var newBuildings =  getNewBuildings(Buildings);

        if (newBuildings is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewBuildings));
        }

        if (newBuildings.Length != Buildings.Length)
        {
            throw new ArgumentException("Changed number of slots in city", nameof(getNewBuildings));
        }

        return new(newBuildings.ToArray());
    }

    private City(Building?[] buildings) : this(buildings.Length)
    {
        ArgumentNullException.ThrowIfNull(buildings);

        Buildings = buildings.ToArray();
    }
    
    public readonly Building?[] Buildings = [.. Enumerable.Range(0, size).Select(Building? (_) => null)];
}