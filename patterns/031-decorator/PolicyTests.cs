using Policy = InstantPayments.Lessons.Core.Policies.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void DecoratorCountsPhysicalAttempts()
    {
        static int Count(bool perAttempt)
        {
            int attempts = 0, observations = 0;
            void Unstable() { if (++attempts == 1) throw new TimeoutException(); }
            void Observe() => observations++;
            var operation = perAttempt ? Policy.RetryOnce(Policy.Measure(Unstable, Observe))
                                       : Policy.Measure(Policy.RetryOnce(Unstable), Observe);
            operation();
            return observations;
        }
        Assert.Equal(2, Count(true));
        Assert.Equal(1, Count(false));
    }
}
