namespace Townsend.SteamStaffordshire.Client.Domain;

public sealed class Link(int owner, params IReadOnlyCollection<string> cities)
{
    public readonly int Owner = owner;

    public readonly IReadOnlyCollection<string> Cities = cities;
}