namespace Townsend.SteamStaffordshire.Core.Domain;

public sealed class Link
{
    public Link(int owner, params IReadOnlyCollection<string> locations)
    {
        if (locations.Contains(null))
        {
            throw new ArgumentException("Contained null", nameof(locations));
        }
        
        Owner = owner;
        
        Locations = locations;
    }
    
    public readonly int Owner;

    public readonly IReadOnlyCollection<string> Locations;
}