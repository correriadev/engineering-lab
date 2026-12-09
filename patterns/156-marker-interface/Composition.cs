namespace InstantPayments.Lessons.Operations.Composition;

public interface IRedrivable { Guid EventId { get; } }
public sealed record Confirm(Guid EventId) : IRedrivable;
public sealed class Consumer
{
    private readonly HashSet<Guid> observed = [];
    public int Applied { get; private set; }
    public void Receive(IRedrivable message) { if (observed.Add(message.EventId)) Applied++; }
}
