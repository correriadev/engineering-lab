using Pix.Lessons.Operations.Capacity;
using Xunit;

namespace Pix.Lessons.Operations.Tests;

public class CapacityTests
{
    [Fact, Trait("Pattern", "Backpressure")]
    public async Task Blocked_writer_resumes_only_when_a_slot_opens()
    {
        var backlog = new ReceiptBacklog(1);
        await backlog.AddAsync(1);
        var next = backlog.AddAsync(2);
        Assert.False(next.IsCompleted);
        var uncheckedInput = new Queue<int>(Enumerable.Range(1, 1000));
        Assert.Equal(1000, uncheckedInput.Count);
        Assert.Equal(1, await backlog.TakeAsync());
        await next;
        Assert.Equal(2, await backlog.TakeAsync());
    }

    [Fact, Trait("Pattern", "Bulkhead")]
    public void Exports_cannot_take_payment_capacity()
    {
        var lanes = new Bulkheads();
        Assert.True(lanes.Exports.Wait(0));
        Assert.True(lanes.Payments.Wait(0));
        using var shared = new SemaphoreSlim(1);
        Assert.True(shared.Wait(0));
        Assert.False(shared.Wait(0));
    }

    [Fact, Trait("Pattern", "Circuit Breaker")]
    public void Open_circuit_suppresses_traffic_and_probes_after_cooldown()
    {
        long clock = 0;
        int calls = 0;
        string Fail() { calls++; throw new IOException(); }
        var circuit = new PartnerCircuit(() => clock, 5);
        Assert.Throws<IOException>(() => circuit.Query(Fail));
        Assert.Throws<InvalidOperationException>(() => circuit.Query(Fail));
        Assert.Equal(1, calls);
        Assert.Throws<IOException>(() => Fail());
        Assert.Equal(2, calls);
        clock += 5;
        Assert.Equal("liquidado", circuit.Query(() => "liquidado"));
        Assert.Equal("ok", circuit.Query(() => "ok"));
    }

    [Fact, Trait("Pattern", "Fallback")]
    public void Fallback_exposes_age_and_source_instead_of_assuming_success()
    {
        Observation Offline() => throw new IOException();
        var last = new Observation("pendente", 4, "parceiro");
        var observation = PartnerQueries.WithFallback(Offline, last);
        Assert.Equal(new Observation("pendente", 4, "cache"), observation);
        Observation unsafeDefault;
        try { unsafeDefault = Offline(); }
        catch (IOException) { unsafeDefault = new("liquidado", 9, "default"); }
        Assert.NotEqual(last.Status, unsafeDefault.Status);
    }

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

    [Fact, Trait("Pattern", "Load Shedding")]
    public async Task Shed_new_optional_work_before_acknowledging_it()
    {
        var lane = new ReceiptBacklog(1);
        Assert.True(lane.TryAdmit(1));
        Assert.False(lane.TryAdmit(2));
        Assert.Equal(1, await lane.TakeAsync());
        Assert.True(lane.TryAdmit(3));
        var discardOldest = new Queue<int>(new[] { 1 });
        discardOldest.Dequeue(); discardOldest.Enqueue(2);
        Assert.DoesNotContain(1, discardOldest);
    }

    [Fact, Trait("Pattern", "Queue-Based Load Leveling")]
    public void Restart_preserves_unacknowledged_receipt_jobs()
    {
        string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        try {
            Guid[] jobs = [Guid.NewGuid(), Guid.NewGuid()];
            var first = new ReceiptSpool(dir);
            foreach (var job in jobs) first.Add(job);
            first.Ack(jobs[0]);
            Assert.Equal(new[] { jobs[1] }, new ReceiptSpool(dir).Pending());
            var volatileQueue = new Queue<Guid>(jobs);
            volatileQueue = new Queue<Guid>();
            Assert.Empty(volatileQueue);
        } finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Fact, Trait("Pattern", "Rate Limiting")]
    public void Clients_have_independent_windows()
    {
        var limiter = new PerClientWindow(1, 10);
        Assert.True(limiter.Allow("A", 0)); Assert.False(limiter.Allow("A", 9));
        Assert.True(limiter.Allow("B", 9)); Assert.True(limiter.Allow("A", 10));
        var global = new PerClientWindow(1, 10);
        Assert.True(global.Allow("*", 0)); Assert.False(global.Allow("*", 9));
    }

    [Fact, Trait("Pattern", "Retry")]
    public async Task Retry_keeps_identity_across_loss_after_commit()
    {
        var ids = new HashSet<string>();
        int calls = 0;
        Task<int> Commit(string id, CancellationToken token)
        {
            ids.Add(id);
            return ++calls == 1 ? Task.FromException<int>(new IOException()) : Task.FromResult(ids.Count);
        }
        Assert.Equal(1, await PartnerQueries.Retry("P1", 2, Commit));
        Assert.Equal(2, calls);
        ids.Clear(); calls = 0;
        Assert.Equal(2, await PartnerQueries.Retry("P1", 2, (_, token) => Commit(Guid.NewGuid().ToString(), token)));
        using var cancel = new CancellationTokenSource();
        int tries = 0;
        async Task<int> Hanging(string id, CancellationToken token)
        {
            tries++; await Task.Delay(Timeout.InfiniteTimeSpan, token); return 1;
        }
        var inFlight = PartnerQueries.Retry("P1", 3, Hanging, cancel.Token);
        cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => inFlight);
        Assert.Equal(1, tries);
    }

    [Fact, Trait("Pattern", "Throttling")]
    public void Export_pacing_keeps_interactive_work_available_between_ticks()
    {
        var sequence = new List<string>(); var pacer = new ExportPacer(1);
        foreach (var e in new[] { "e1", "e2" }) pacer.Submit(() => sequence.Add(e));
        pacer.Tick(); sequence.Add("pix"); pacer.Tick();
        Assert.Equal(new[] { "e1", "pix", "e2" }, sequence);
        sequence.Clear();
        foreach (var e in new[] { "e1", "e2" }) sequence.Add(e);
        sequence.Add("pix");
        Assert.Equal(2, sequence.IndexOf("pix"));
    }
}
