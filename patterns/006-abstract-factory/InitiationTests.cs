using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{

    [Fact]
    public void AbstractFactoryKeepsValidatorAndEncoderCompatible()
    {
        var key = new KeyRoute();
        Assert.Equal("key:a@lab", Routes.Submit(key, "a@lab"));
        Assert.Throws<FormatException>(() => Routes.Submit(new AccountRoute(), "a@lab"));
        var mixed = key.Validator("a@lab") ? new AccountRoute().Encoder("a@lab") : null;
        Assert.Equal("account:a@lab", mixed);
    }
}
