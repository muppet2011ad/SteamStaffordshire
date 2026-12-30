using System.Collections.Immutable;

namespace Townsend.SteamStaffordshire.Client.Domain;

/// <summary>
/// Represents a market location on the map
/// </summary>
/// <param name="size">Number of slots in the location</param>
public sealed class Market(int size)
{
    public Market WithMerchants(Func<ImmutableArray<Merchant?>, IEnumerable<Merchant?>> getNewMerchants)
    {
        ArgumentNullException.ThrowIfNull(getNewMerchants);
        
        var newMerchants =  getNewMerchants(Merchants);

        if (newMerchants is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewMerchants));
        }

        newMerchants = newMerchants.ToArray();

        if (newMerchants.Count() != Merchants.Length)
        {
            throw new ArgumentException("Changed number of slots in market", nameof(getNewMerchants));
        }

        return new([..newMerchants]);
    }

    private Market(ImmutableArray<Merchant?> merchants) : this(merchants.Length)
    {
        Merchants = merchants;
    }
    
    public readonly ImmutableArray<Merchant?> Merchants = [.. Enumerable.Range(0, size).Select(Merchant? (_) => null)];
}