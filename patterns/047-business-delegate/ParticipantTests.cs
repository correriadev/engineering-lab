using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{

    [Fact]
    public void BusinessDelegateKeepsChannelResolutionConsistent()
    {
        var directory = new Dictionary<string, string> { ["payee@lab"] = "B" };
        var service = new DestinationDelegate(key => directory[key]);
        var app = (Func<string, string>)service.For;
        var portal = (Func<string, string>)service.For;
        var copiedPortal = new Dictionary<string, string>(directory);
        directory["payee@lab"] = "C";
        Assert.Equal("C", app("payee@lab"));
        Assert.Equal(app("payee@lab"), portal("payee@lab"));
        Assert.NotEqual(app("payee@lab"), copiedPortal["payee@lab"]);
    }
}
