namespace Townsend.SteamStaffordshire.Client.Domain;

/// <summary>
/// Represents the global market for iron and coal
/// </summary>
public sealed class GlobalMarket()
{
    public GlobalMarket WithCoalCount(int coalCount)
        => new (coalCount, IronCount);
    
    public GlobalMarket WithIronCount(int ironCount)
        => new  (CoalCount, ironCount);
    
    public readonly int CoalCount = 0;

    public readonly int IronCount = 0;
    
    private GlobalMarket(int coalCount, int ironCount) : this()
    {
        CoalCount = coalCount;
        IronCount = ironCount;
    }
}