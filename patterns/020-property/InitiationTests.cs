using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{

    [Fact]
    public void PropertyTracksKeyAndExtensionType()
    {
        var properties = new ReceiptProperties();
        var channel = new PropertyKey<string>("channel");
        properties.Set(channel, "app");
        Assert.Equal("app", properties.Get(channel));
        Assert.Throws<KeyNotFoundException>(() => properties.Get(new PropertyKey<string>("chanel")));
        Assert.Throws<FormatException>(() => properties.Get(new PropertyKey<long>("channel")));
        var open = new Dictionary<string, object> { ["cents"] = true };
        Assert.Throws<InvalidCastException>(() => (long)open["cents"]);
    }
}
