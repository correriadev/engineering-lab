using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Balking")]
    public void Refusal_is_scoped_to_the_running_batch()
    {
        var jobs = new BatchAdmissions();
        Assert.True(jobs.Start("day/1")); Assert.False(jobs.Start("day/1")); Assert.True(jobs.Start("day/2"));
        jobs.Finish("day/1"); Assert.True(jobs.Start("day/1"));
        var coarse = new BatchAdmissions();
        Assert.True(coarse.Start("day")); Assert.False(coarse.Start("day"));
    }
}
