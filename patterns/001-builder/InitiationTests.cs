using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{
    private static readonly Transfer Sample = new(new(new("a")), new(new("b")), new(8000));

    [Fact]
    public void BuilderKeepsFirstPaymentIndependent()
    {
        var builder = new ReceiptBuilder(Sample).Add("first");
        var original = builder.Build();
        builder.Add("second").Build();
        Assert.Equal("first", Assert.Single(original.Notes));
        var shared = new SharedNotesBuilder(Sample);
        shared.Add("first");
        var leaked = shared.Build();
        shared.Add("second");
        Assert.Equal(2, leaked.Notes.Count);
    }
}
