using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{

    [Fact]
    public void FactoryRefusesUnrecognizedMode()
    {
        Assert.Equal("account:123", Routes.Submit(Routes.Create("account"), "123"));
        Assert.Throws<ArgumentException>(() => Routes.Create("invented"));
        static IRouteFactory DefaultAccount(string mode) => mode == "key" ? new KeyRoute() : new AccountRoute();
        Assert.Equal("account:123", Routes.Submit(DefaultAccount("invented"), "123"));
    }
}
