namespace Townsend.BrassBirmingham.Client.Domain;

/// <summary>
/// Represents an individual merchant within an export market
/// </summary>
public sealed class Merchant
{
    public Merchant(MerchantType type)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }
        
        Type = type;
    }

    public MerchantType Type { get; set; }
    
    public bool HasBeer { get; set; }
    
    public enum MerchantType
    {
        Any,
        Pottery,
        Mill
    }
}