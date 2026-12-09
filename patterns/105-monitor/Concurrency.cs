namespace InstantPayments.Lessons.Operations.Concurrency;
public sealed class PageMonitor
{
    private readonly Queue<int> pages = new();
    private readonly object gate = new();
    public void Add(int page) { lock (gate) { pages.Enqueue(page); Monitor.PulseAll(gate); } }
    public bool Get(out int page, TimeSpan timeout)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        lock (gate)
        {
            while (pages.Count == 0)
            {
                var remaining = timeout - timer.Elapsed;
                if (remaining <= TimeSpan.Zero) { page = default; return false; }
                Monitor.Wait(gate, remaining);
            }
            page = pages.Dequeue();
            return true;
        }
    }
}
