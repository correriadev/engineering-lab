using System.Diagnostics;
using System.Threading.Channels;

namespace InstantPayments.Lessons.Operations.Capacity;

public enum Workload { Export, Payment }

public sealed record LoadSnapshot(
    int Received,
    int Accepted,
    int Rejected,
    int Pending,
    int Running,
    int Completed,
    int Failed,
    int Backlog,
    int PeakBacklog,
    double? QueueP95Milliseconds,
    double? EndToEndP95Milliseconds);

/// <summary>Bounded in-process worker queues shared by the two study handlers or partitioned by workload.</summary>
public sealed class BulkheadLoad : IAsyncDisposable
{
    private sealed class Measurements
    {
        public int Received, Rejected, Running, Completed, Failed, PeakBacklog;
        public List<double> QueueTimes { get; } = [];
        public List<double> ElapsedTimes { get; } = [];

        public int Accepted => Received - Rejected;
        public int Pending => Accepted - Completed - Failed;
        public int Backlog => Pending - Running;

        public LoadSnapshot Read() => new(Received, Accepted, Rejected, Pending, Running,
            Completed, Failed, Backlog, PeakBacklog, P95(QueueTimes), P95(ElapsedTimes));

        private static double? P95(List<double> values)
        {
            if (values.Count == 0) return null;
            var samples = values.Order().ToArray();
            return samples[(int)Math.Ceiling(samples.Length * 0.95) - 1];
        }
    }

    private sealed record Job(Workload Category, long Arrival, Func<Task> Handler, TaskCompletionSource<bool> Result);
    private sealed class Lane
    {
        public Channel<Job> Queue { get; }
        public Task Workers { get; }

        public Lane(int concurrency, int backlog, Func<Job, Task> execute)
        {
            Queue = Channel.CreateBounded<Job>(new BoundedChannelOptions(backlog)
            {
                FullMode = BoundedChannelFullMode.Wait,
                SingleReader = concurrency == 1
            });

            Workers = Task.WhenAll(Enumerable.Range(0, concurrency).Select(_ => Task.Run(async () =>
            {
                await foreach (var job in Queue.Reader.ReadAllAsync())
                    await execute(job);
            })));
        }
    }

    private readonly object gate = new();
    private readonly Measurements exports = new(), payments = new();
    private readonly Lane exportLane, paymentLane;
    private readonly Func<Task> slowExport, quickPayment;

    public BulkheadLoad(bool isolated, Func<Task> slowExport, Func<Task> quickPayment)
    {
        this.slowExport = slowExport;
        this.quickPayment = quickPayment;
        // Both profiles have the same budget: two workers and six queue slots.
        exportLane = new Lane(isolated ? 1 : 2, isolated ? 3 : 6, Run);
        paymentLane = isolated ? new Lane(1, 3, Run) : exportLane;
    }

    public Task<bool> ExportAsync() => Admit(exportLane, Workload.Export, slowExport);
    public Task<bool> ReadPaymentAsync() => Admit(paymentLane, Workload.Payment, quickPayment);

    public LoadSnapshot Snapshot(Workload workload)
    {
        lock (gate) return Metrics(workload).Read();
    }

    private Measurements Metrics(Workload workload) => workload == Workload.Export ? exports : payments;

    private Task<bool> Admit(Lane lane, Workload workload, Func<Task> handler)
    {
        var reply = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var job = new Job(workload, Stopwatch.GetTimestamp(), handler, reply);
        lock (gate)
        {
            var metrics = Metrics(workload);
            metrics.Received++;
            if (!lane.Queue.Writer.TryWrite(job))
            {
                metrics.Rejected++;
                return Task.FromResult(false);
            }
            metrics.PeakBacklog = Math.Max(metrics.PeakBacklog, metrics.Backlog);
        }
        return reply.Task;
    }

    private async Task Run(Job job)
    {
        var metrics = Metrics(job.Category);
        lock (gate)
        {
            metrics.Running++;
            metrics.QueueTimes.Add(Stopwatch.GetElapsedTime(job.Arrival).TotalMilliseconds);
        }
        try
        {
            await job.Handler();
            lock (gate)
            {
                metrics.Running--;
                metrics.Completed++;
                metrics.ElapsedTimes.Add(Stopwatch.GetElapsedTime(job.Arrival).TotalMilliseconds);
            }
            job.Result.TrySetResult(true);
        }
        catch (Exception ex)
        {
            lock (gate) { metrics.Running--; metrics.Failed++; }
            job.Result.TrySetException(ex);
        }
    }

    public async ValueTask DisposeAsync()
    {
        exportLane.Queue.Writer.TryComplete();
        paymentLane.Queue.Writer.TryComplete();
        await Task.WhenAll(exportLane.Workers, paymentLane.Workers);
    }
}
