using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{
    private static readonly Transfer Sample = new(new(new("a")), new(new("b")), new(8000));

    [Fact]
    public void StepBuilderOnlyExposesTheNextStage()
    {
        Assert.Equal(Sample, Steps.From(Sample.From).To(Sample.To).Pay(Sample.Amount));
        // Public return types determine what an incomplete consumer can call.
        Assert.Empty(ConsumerCompiler.Errors("Steps.From(new(new(\"A\"))).To(new(new(\"B\"))).Pay(new(8000))"));
        Assert.Contains("CS1061", ConsumerCompiler.Errors("Steps.From(new(new(\"A\"))).Pay(new(8000))"));
        var incomplete = new UnsafeDraft { Amount = Sample.Amount };
        Assert.Null(incomplete.Build().Destination);
    }
    private sealed class UnsafeDraft
    {
        public string? Destination { get; set; }
        public Money Amount { get; set; }
        public (string? Destination, Money Amount) Build() => (Destination, Amount);
    }
}
