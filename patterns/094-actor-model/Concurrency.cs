using System.Threading.Channels;

namespace InstantPayments.Lessons.Operations.Concurrency;

public sealed class AccountMailbox : IAsyncDisposable
{
    private readonly Channel<Func<ValueTask>> inbox = Channel.CreateUnbounded<Func<ValueTask>>(
        new UnboundedChannelOptions { SingleReader = true });
    private readonly Task reader;
    public AccountMailbox() => reader = RunAsync();
    public ValueTask Post(Func<ValueTask> command) => inbox.Writer.WriteAsync(command);
    private async Task RunAsync()
    {
        await foreach (var command in inbox.Reader.ReadAllAsync()) await command();
    }
    public async ValueTask DisposeAsync() { inbox.Writer.Complete(); await reader; }
}

// A single account actor owns this journal. Each accepted command is durable before the reply.
// A new actor can recover by replay. The actor serializes access; this file is not a cross-process lock.
public sealed class JournalAccount(string path, long initial)
{
    public long Available => initial - (File.Exists(path)
        ? File.ReadLines(path).Select(long.Parse).Sum() : 0);
    public void Reserve(long amount)
    {
        if (amount <= 0 || amount > Available) throw new InvalidOperationException("balance");
        using var stream = new FileStream(path, FileMode.Append, FileAccess.Write);
        using var writer = new StreamWriter(stream);
        writer.WriteLine(amount); writer.Flush(); stream.Flush(true);
    }
}
public sealed class LockedAccount(long balance)
{
    private readonly object gate = new();
    public bool Reserve(long amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        lock (gate)
        {
            if (balance < amount) return false;
            balance -= amount; return true;
        }
    }
}
