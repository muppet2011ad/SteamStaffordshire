namespace Townsend.BrassBirmingham.Client.Domain;

/// <summary>
/// Represents a constructed building within a location
/// </summary>
public sealed class Building
{
    public Building(BuildingType type, int level, int owner, int resourceCount = 0)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }
        
        Type = type;
        Level = level;
        Owner = owner;
        ResourceCount = resourceCount;
    }
    
    public BuildingType Type { get; init; }

    public int Level { get; }

    public int ResourceCount { get; set; }

    public bool Flipped { get; set; }

    public int Owner { get; }
    
    public enum BuildingType
    {
        BoxFactory,
        CottonMill,
        Brewery,
        Pottery,
        IronWorks,
        CoalMine
    }   
}