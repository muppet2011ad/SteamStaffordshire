namespace Townsend.SteamStaffordshire.Client.Domain;

/// <summary>
/// Represents an individual merchant within an export market
/// </summary>
public sealed class Merchant
{
    public Merchant(MerchantType type) : this(type, true) { }

    public readonly MerchantType Type;

    public readonly bool HasBeer;

    public Merchant WithHasBeer(bool hasBeer)
        => new (Type, hasBeer);

    private Merchant(MerchantType type, bool hasBeer)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }
        
        Type = type;
        HasBeer = hasBeer;
    }
    
    public enum MerchantType
    {
        Any,
        Pottery,
        Mill
    }
}