namespace InstantPayments.Lessons.Operations.Closing;

public static class Locality
{
    public sealed record Node(long Amount, Node? Next);
    public static long Sum(long[] amounts) => amounts.Sum();
    public static long Sum(Node? cursor)
    {
        long sum = 0;
        while (cursor != null) { sum += cursor.Amount; cursor = cursor.Next; }
        return sum;
    }
}
