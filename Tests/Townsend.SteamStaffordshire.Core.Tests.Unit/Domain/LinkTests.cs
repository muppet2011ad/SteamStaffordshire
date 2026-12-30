using Townsend.SteamStaffordshire.Core.Domain;

namespace Townsend.SteamStaffordshire.Core.Tests.Unit.Domain;

public class LinkTests
{
    public static IEnumerable<TestCaseData> Constructor_calls_with_invalid_arguments()
    {
        yield return new TestCaseData(new Func<Link>(() => new Link(0, "decoy", null!)))
            .SetName("Null location");
    }

    [TestCaseSource(nameof(Constructor_calls_with_invalid_arguments))]
    public void Cannot_construct_with_invalid_arguments(Func<Link> constructorCall)
    {
        Assert.That(constructorCall, Throws.TypeOf<ArgumentException>());
    }
    
    [Test]
    public void Properties_are_set_correctly()
    {
        var link = new Link(1337, "loc-a", "loc-b");
        
        Assert.That(link.Owner, Is.EqualTo(1337));
        
        Assert.That(link.Locations, Is.EquivalentTo(["loc-a", "loc-b"]));
    }
}