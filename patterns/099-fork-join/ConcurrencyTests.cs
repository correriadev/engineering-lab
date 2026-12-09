using InstantPayments.Lessons.Operations.Concurrency;

namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Fork/Join")]
    public async Task Joining_half_open_chunks_does_not_double_count_the_boundary()
    {
        string[] file = ["8000", "-1000", "2000"];
        Assert.Equal(9000, await ParallelClose.Total(file, 2));
        Assert.Equal(8000, file.Take(2).Concat(file.Skip(1)).Sum(long.Parse));
    }
}
