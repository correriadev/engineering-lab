namespace InstantPayments.Lessons.Core.Settlement;

public enum Phase { Accepted, Pending, Settled, Rejected }
public sealed record Change(string EventId, string PaymentId, Phase Phase, long Cents);

public sealed class Topic
{
    private readonly List<Queue<Change>> subscriptions = [];
    public Queue<Change> Subscribe()
    {
        var queue = new Queue<Change>();
        subscriptions.Add(queue);
        return queue;
    }
    public void Publish(Change e)
    {
        foreach (var queue in subscriptions) queue.Enqueue(e);
    }
}
