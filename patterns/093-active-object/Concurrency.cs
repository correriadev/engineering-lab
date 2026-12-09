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
