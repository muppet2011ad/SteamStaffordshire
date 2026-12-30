namespace Townsend.SteamStaffordshire.Client.Domain;

/// <summary>
/// Represents a market location on the map
/// </summary>
/// <param name="size">Number of slots in the location</param>
public sealed class Market(int size)
{
    public Market WithMerchants(Func<Merchant?[], Merchant?[]> getNewMerchants)
    {
        ArgumentNullException.ThrowIfNull(getNewMerchants);
        
        var newMerchants =  getNewMerchants(Merchants);

        if (newMerchants is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewMerchants));
        }

        if (newMerchants.Length != Merchants.Length)
        {
            throw new ArgumentException("Changed number of slots in market", nameof(getNewMerchants));
        }

        return new(newMerchants.ToArray());
    }

    private Market(Merchant?[] merchants) : this(merchants.Length)
    {
        ArgumentNullException.ThrowIfNull(Merchants);

        Merchants = Merchants.ToArray();
    }
    
    public readonly Merchant?[] Merchants = [.. Enumerable.Range(0, size).Select(Merchant? (_) => null)];
}