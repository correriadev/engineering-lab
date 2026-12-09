using InstantPayments.Lessons.Operations.Capacity;
using Xunit.Abstractions;

namespace InstantPayments.Lessons.Operations.Tests;

public class CapacityTests(ITestOutputHelper output)
{

    [Fact, Trait("Pattern", "Fan-Out/Fan-In")]
    public async Task Partial_close_identifies_missing_source()
    {
        var source = new Dictionary<string, Func<Task<long>>> {
            ["A"] = () => Task.FromResult(8000L), ["B"] = () => Task.FromException<long>(new IOException())
        };
        var result = await PartnerQueries.Gather(source);
        Assert.Equal(8000, result.Subtotal);
        Assert.Equal(new[] { "B" }, result.Missing);
        var silentlyComplete = source.Values.Select(f => f()).Select(t => t.IsCompletedSuccessfully ? t.Result : 0).Sum();
        Assert.Equal(result.Subtotal, silentlyComplete);
        Assert.NotEmpty(result.Missing);
    }
}
