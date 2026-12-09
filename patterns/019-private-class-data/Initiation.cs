namespace InstantPayments.Lessons.Core.Initiation;

public sealed class Reservation(long opening)
{
    private long reserved;
    public long Reserved => reserved;
    public long Available => opening - reserved;
    public void Hold(long cents)
    {
        if (cents <= 0 || cents > Available) throw new ArgumentOutOfRangeException(nameof(cents));
        reserved += cents;
    }
}
