using Pix.Lessons.Core.Contracts;

namespace Pix.Lessons.Core.Tests;

public class ParticipantTests
{

    [Fact]
    public void BusinessDelegateKeepsChannelResolutionConsistent()
    {
        var directory = new Dictionary<string, string> { ["pix@lab"] = "B" };
        var service = new DestinationDelegate(key => directory[key]);
        var app = (Func<string, string>)service.For;
        var portal = (Func<string, string>)service.For;
        var copiedPortal = new Dictionary<string, string>(directory);
        directory["pix@lab"] = "C";
        Assert.Equal("C", app("pix@lab"));
        Assert.Equal(app("pix@lab"), portal("pix@lab"));
        Assert.NotEqual(app("pix@lab"), copiedPortal["pix@lab"]);
    }
}
