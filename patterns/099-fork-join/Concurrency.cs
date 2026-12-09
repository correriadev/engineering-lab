namespace InstantPayments.Lessons.Operations.Concurrency;
public static class ParallelClose
{
    public static async Task<long> Total(string[] lines, int chunkSize) =>
        (await Task.WhenAll(lines.Chunk(chunkSize)
            .Select(chunk => Task.Run(() => chunk.Sum(line => long.Parse(line)))))).Sum();
}
