namespace Townsend.SteamStaffordshire.Client.Domain;

public sealed class Link(int owner, params IReadOnlyCollection<string> locations)
{
    public readonly int Owner = owner;

    public readonly IReadOnlyCollection<string> Locations = locations;
}