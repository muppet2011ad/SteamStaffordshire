namespace Townsend.SteamStaffordshire.Client.Domain.Player;

/// <summary>
/// All elements of a player's state that are considered public information
/// </summary>
public sealed class PublicPlayer()
{
    public PublicPlayer WithMoney(int money)
        => new (money, Spent, BuiltOrDeveloped);

    public PublicPlayer WithSpent(int spent)
        => new(Money, spent, BuiltOrDeveloped);

    public PublicPlayer WithBuiltOrDeveloped(BuildingType type, Func<int, int> getNewBuiltOrDeveloped)
    {
        ArgumentNullException.ThrowIfNull(getNewBuiltOrDeveloped);

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }
        
        var newValue = getNewBuiltOrDeveloped(BuiltOrDeveloped[type]);

        var newBuiltOrDeveloped = BuiltOrDeveloped.ToDictionary();
        
        newBuiltOrDeveloped[type] = newValue;
        
        return new (Money, Spent, newBuiltOrDeveloped);
    }
    
    public PublicPlayer WithBuiltOrDeveloped
        (Func<IReadOnlyDictionary<BuildingType, int>, IDictionary<BuildingType, int>> getNewBuiltOrDeveloped)
    {
        ArgumentNullException.ThrowIfNull(getNewBuiltOrDeveloped);
        
        var newBuiltOrDeveloped = getNewBuiltOrDeveloped(BuiltOrDeveloped);

        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (newBuiltOrDeveloped is null)
        {
            throw new ArgumentException("Returned null", nameof(getNewBuiltOrDeveloped));
        }

        return new PublicPlayer(Money, Spent, newBuiltOrDeveloped.ToDictionary());
    }
    
    public readonly int Money = 0;

    public readonly int Spent = 0;

    public readonly IReadOnlyDictionary<BuildingType, int> BuiltOrDeveloped = 
        Enum.GetValues<BuildingType>().ToDictionary(k => k, _ => 0);
    
    private PublicPlayer(int money, int spent, IReadOnlyDictionary<BuildingType, int> builtOrDeveloped) : this()
    {
        ArgumentNullException.ThrowIfNull(builtOrDeveloped);
        
        Money = money;
        Spent = spent;
        BuiltOrDeveloped = builtOrDeveloped.ToDictionary();
    }
}