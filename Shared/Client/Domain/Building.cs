namespace Townsend.SteamStaffordshire.Client.Domain;

/// <summary>
/// Represents a constructed building within a location
/// </summary>
public sealed class Building
{
    public Building(BuildingType type, int level, int owner)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }
        
        Type = type;
        Level = level;
        Owner = owner;
        ResourceCount = 0;
        Flipped = false;
    }

    public Building WithFlipped(bool flipped)
        => new (Type, Level, Owner, ResourceCount, flipped);

    public Building WithResourceCount(int resourceCount)
        => new (Type, Level, Owner, resourceCount, Flipped);

    public readonly BuildingType Type;

    public readonly int Level;

    public readonly int ResourceCount;

    public readonly bool Flipped;

    public readonly int Owner;
    
    private Building(BuildingType type, int level, int owner, int resourceCount, bool flipped) 
        : this(type, level, owner)
    {
        ResourceCount = resourceCount;
        Flipped = flipped;
    }
}