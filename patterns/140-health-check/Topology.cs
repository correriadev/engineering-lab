namespace InstantPayments.Lessons.Operations.Topology;
public sealed record OutboxHealth(bool ProcessAlive, bool DatabaseWritable, bool BrokerReachable)
{
    public bool Alive => ProcessAlive;
    public bool ReadyToAccept => Alive && DatabaseWritable;
    public bool ReadyToDeliver => ReadyToAccept && BrokerReachable;
}
