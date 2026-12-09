using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{

    [Fact]
    public void FactoryKitDetectsMissingRouteBeforeReserving()
    {
        var modes = new Dictionary<string, Func<IRouteFactory>> { ["key"] = () => new KeyRoute() };
        Assert.Throws<ArgumentException>(() => new RouteKit(modes, ["key", "account"]));
        var account = new Reservation(10000);
        account.Hold(8000);
        Assert.Throws<KeyNotFoundException>(() => modes["account"]());
        Assert.Equal(2000, account.Available);
    }
}
