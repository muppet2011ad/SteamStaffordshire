namespace Townsend.BrassBirmingham.Client.Domain;

public sealed class Link(int owner, params IReadOnlyCollection<string> cities)
{
    public int Owner = owner;

    public IReadOnlyCollection<string> Cities { get; } = cities;
}