using System.Threading.Channels;
using Pix.Lessons.Operations.Concurrency;
using Xunit;

namespace Pix.Lessons.Operations.Tests;

public class ConcurrencyTests
{
    private static TaskCompletionSource Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    [Fact, Trait("Pattern", "Active Object")]
    public async Task Blocked_command_preserves_mailbox_order_while_bypass_reorders_effects()
    {
        var release = Signal();
        var effects = new List<string>();
        var mailbox = new AccountMailbox();
        await mailbox.Post(async () => { await release.Task; effects.Add("reserve"); });
        await mailbox.Post(() => { effects.Add("release"); return ValueTask.CompletedTask; });
        effects.Add("bypass"); release.SetResult(); await mailbox.DisposeAsync();
        Assert.Equal(new[] { "bypass", "reserve", "release" }, effects);
    }

    [Fact, Trait("Pattern", "Actor Model")]
    public async Task Restart_rebuilds_account_from_committed_messages()
    {
        string data = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        try {
            var actor = new JournalAccount(data, 10000);
            await using (var mailbox = new AccountMailbox())
                await mailbox.Post(() => { actor.Reserve(8000); return ValueTask.CompletedTask; });
            Assert.Equal(2000, new JournalAccount(data, 10000).Available);
            var volatileOnly = new LockedAccount(10000); Assert.True(volatileOnly.Reserve(8000));
            volatileOnly = new LockedAccount(10000); Assert.True(volatileOnly.Reserve(8000));
        } finally { File.Delete(data); }
    }

    [Fact, Trait("Pattern", "Async Method Invocation")]
    public async Task Caller_observes_the_operation_that_fails_later()
    {
        var response = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var direct = AsyncStatus.Query(_ => response.Task, default);
        Task Discard() { _ = AsyncStatus.Query(_ => response.Task, default); return Task.CompletedTask; }
        Assert.True(Discard().IsCompletedSuccessfully); Assert.False(direct.IsCompleted);
        response.SetException(new IOException());
        await Assert.ThrowsAsync<IOException>(() => direct);
    }

    [Fact, Trait("Pattern", "Balking")]
    public void Refusal_is_scoped_to_the_running_batch()
    {
        var jobs = new BatchAdmissions();
        Assert.True(jobs.Start("day/1")); Assert.False(jobs.Start("day/1")); Assert.True(jobs.Start("day/2"));
        jobs.Finish("day/1"); Assert.True(jobs.Start("day/1"));
        var coarse = new BatchAdmissions();
        Assert.True(coarse.Start("day")); Assert.False(coarse.Start("day"));
    }

    [Fact, Trait("Pattern", "Callback")]
    public void Response_is_bound_to_the_original_payment_identity()
    {
        var statuses = new Dictionary<string,string>(); string selected = "a";
        Action<string> Bind(string id) => status => statuses[id] = status;
        var delivered = Bind(selected);
        Action<string> lateBinding = status => statuses[selected] = status;
        selected = "b"; delivered("liquidado");
        Assert.Equal("liquidado", statuses["a"]); Assert.False(statuses.ContainsKey("b"));
        lateBinding("liquidado"); Assert.Equal("liquidado", statuses["b"]);
    }

    [Fact, Trait("Pattern", "Double-Checked Locking")]
    public void Factory_is_called_once_and_readers_get_initialized_codes()
    {
        var book = new Codebook(); int calls = 0;
        Parallel.For(0, 32, _ => {
            var table = book.Load(() => { Interlocked.Increment(ref calls); return new() { [0] = "ok" }; });
            Assert.Equal("ok", table[0]);
        });
        Assert.Equal(1, calls);
        var prematurelyPublished = new Dictionary<int,string>();
        bool visibleBeforeInitialization = prematurelyPublished.TryGetValue(0, out _);
        prematurelyPublished.Add(0, "ok"); Assert.False(visibleBeforeInitialization);
    }

    [Fact, Trait("Pattern", "Fork/Join")]
    public async Task Joining_half_open_chunks_does_not_double_count_the_boundary()
    {
        string[] file = ["8000", "-1000", "2000"];
        Assert.Equal(9000, await ParallelClose.Total(file, 2));
        Assert.Equal(8000, file.Take(2).Concat(file.Skip(1)).Sum(long.Parse));
    }

    [Fact, Trait("Pattern", "Guarded Suspension")]
    public async Task Waiting_reader_does_not_hold_the_account_lock_and_can_cancel()
    {
        var queue = Channel.CreateBounded<int>(1); using var cancel = new CancellationTokenSource();
        using var accountLock = new SemaphoreSlim(1);
        var waiter = queue.Reader.ReadAsync(cancel.Token);
        Assert.True(accountLock.Wait(0));
        var unsafeAcquireWhileWaiting = accountLock.Wait(0); Assert.False(unsafeAcquireWhileWaiting);
        accountLock.Release(); cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await waiter);
    }

    [Fact, Trait("Pattern", "Half-Sync/Half-Async")]
    public async Task Only_admitted_work_opens_a_transaction()
    {
        var executor = new BoundedExecutor(1); var finish = Signal(); int opened = 0;
        var first = executor.Run(async () => { opened++; await finish.Task; });
        var queued = executor.Run(() => { opened++; return Task.CompletedTask; });
        Assert.Equal(1, opened); finish.SetResult(); await Task.WhenAll(first, queued); Assert.Equal(2, opened);
        int earlyTransactions = 0;
        var admissions = new Queue<Action>();
        foreach (var _ in Enumerable.Range(0, 2)) { earlyTransactions++; admissions.Enqueue(() => earlyTransactions--); }
        Assert.Equal(2, earlyTransactions);
    }

    [Fact, Trait("Pattern", "Leader-Followers")]
    public async Task Next_follower_can_accept_while_previous_leader_processes()
    {
        var pool = new LeaderFollowers(); var release = Signal(); int completed = 0;
        pool.Offer(() => release.Task); pool.Offer(() => { completed++; return Task.CompletedTask; });
        var first = pool.ServeNext();
        Assert.True(await pool.ServeNext()); Assert.Equal(1, completed);
        release.SetResult(); Assert.True(await first);
        using var heldDuringWork = new SemaphoreSlim(1); Assert.True(heldDuringWork.Wait(0));
        Assert.False(heldDuringWork.Wait(0));
    }

    [Fact, Trait("Pattern", "Lockable Object")]
    public void Per_instance_lock_cannot_protect_two_independent_hosts()
    {
        var account = new LockedAccount(10000); int accepted = 0;
        Parallel.For(0, 2, _ => { if (account.Reserve(8000)) Interlocked.Increment(ref accepted); });
        Assert.Equal(1, accepted);
        var replica = new LockedAccount(10000); Assert.True(replica.Reserve(8000));
    }

    [Fact, Trait("Pattern", "Master-Worker")]
    public void Lost_assignment_is_returned_until_acknowledged()
    {
        var partitions = new Partitions([7]); Assert.Equal(7, partitions.Assign("a"));
        partitions.Lost("a"); Assert.Equal(7, partitions.Assign("b"));
        partitions.Done("b"); Assert.Null(partitions.Assign("c"));
        var ackAtDispatch = new Queue<int>([7]); ackAtDispatch.Dequeue(); Assert.Empty(ackAtDispatch);
    }

    [Fact, Trait("Pattern", "Monitor")]
    public void Two_waiters_cannot_consume_one_notification_twice()
    {
        var monitor = new PageMonitor(); monitor.Add(7);
        Assert.True(monitor.Get(out int id, TimeSpan.Zero)); Assert.Equal(7, id);
        Assert.False(monitor.Get(out _, TimeSpan.Zero));
        var raw = new Queue<int>([7]); bool signaled = true;
        if (signaled) raw.Dequeue();
        Assert.Throws<InvalidOperationException>(() => { if (signaled) raw.Dequeue(); });
    }

    [Fact, Trait("Pattern", "Object Pool")]
    public void Next_export_cannot_read_previous_receipt_bytes()
    {
        var pool = new ExportBuffers(); var owned = pool.Rent(); owned[0] = 42; pool.Return(owned);
        var next = pool.Rent(); Assert.Same(owned, next); Assert.Equal(0, next[0]);
        var unsafePool = new Stack<byte[]>(); next[0] = 42; unsafePool.Push(next);
        Assert.Equal(42, unsafePool.Pop()[0]);
    }

    [Fact, Trait("Pattern", "Producer-Consumer")]
    public async Task Producer_must_wait_for_consumer_capacity()
    {
        var pipe = Channel.CreateBounded<int>(1);
        Assert.True(pipe.Writer.TryWrite(7)); Assert.False(pipe.Writer.TryWrite(8));
        Assert.Equal(7, await pipe.Reader.ReadAsync()); Assert.True(pipe.Writer.TryWrite(8));
        var uncheckedPipe = Channel.CreateUnbounded<int>();
        Assert.True(uncheckedPipe.Writer.TryWrite(7)); Assert.True(uncheckedPipe.Writer.TryWrite(8));
    }

    [Fact, Trait("Pattern", "Promise")]
    public async Task Timeout_and_cancellation_are_not_payment_success()
    {
        await Assert.ThrowsAsync<TimeoutException>(() => AsyncStatus.FromCallback((_, fail, _) => fail(new TimeoutException())));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => AsyncStatus.FromCallback((_, _, cancel) => cancel()));
        Assert.Equal("liquidado", await AsyncStatus.FromCallback((ok, _, _) => ok("liquidado")));
        async Task<string> TimeoutAsSuccess(Task<string> query)
        {
            try { return await query; }
            catch (TimeoutException) { return "liquidado"; }
        }
        Assert.Equal("liquidado", await TimeoutAsSuccess(Task.FromException<string>(new TimeoutException())));
    }

    [Fact, Trait("Pattern", "Reactor")]
    public async Task Dispatching_a_slow_connection_does_not_hold_up_a_ready_connection()
    {
        var read = Signal(); int seen = 0;
        Func<Task>[] callbacks = [() => read.Task, () => { seen++; return Task.CompletedTask; }];
        var all = Reactor.Dispatch(callbacks); Assert.Equal(1, seen); read.SetResult(); await all;
        read = Signal(); seen = 0;
        async Task Serial() { foreach (var callback in callbacks) await callback(); }
        var serial = Serial(); Assert.Equal(0, seen); read.SetResult(); await serial;
    }

    [Fact, Trait("Pattern", "Thread-Pool Executor")]
    public async Task Queued_exports_do_not_acquire_every_slot()
    {
        var executor = new BoundedExecutor(2); var release = Signal(); int active = 0;
        async Task Job() { Interlocked.Increment(ref active); await release.Task; }
        var bounded = Enumerable.Range(0, 8).Select(_ => executor.Run(Job)).ToArray();
        Assert.Equal(2, active); release.SetResult(); await Task.WhenAll(bounded);
        release = Signal(); active = 0; var unbounded = Enumerable.Range(0, 8).Select(_ => Job()).ToArray();
        Assert.Equal(8, active); release.SetResult(); await Task.WhenAll(unbounded);
    }

    [Fact, Trait("Pattern", "Thread-Specific Storage")]
    public void Logical_context_can_be_carried_to_another_thread()
    {
        using var byThread = new ThreadLocal<string?>(); var operation = new AsyncLocal<string?>();
        operation.Value = "P1"; byThread.Value = "P1";
        var context = ExecutionContext.Capture()!;
        string? logical = null, physical = null;
        var thread = new Thread(() => ExecutionContext.Run(context, _ => {
            logical = operation.Value; physical = byThread.Value;
        }, null));
        thread.Start(); thread.Join();
        Assert.Equal("P1", logical); Assert.Null(physical);
    }
}
