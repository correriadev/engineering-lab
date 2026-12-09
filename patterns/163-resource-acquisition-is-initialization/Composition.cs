namespace InstantPayments.Lessons.Operations.Composition;

public static class ResourceScope
{
    public static T With<T>(Func<IDisposable> open, Func<T> work)
    {
        using var resource = open(); return work();
    }
    public static async Task Read(Func<IAsyncDisposable> open, Func<CancellationToken,Task> read,
        CancellationToken token)
    {
        await using var resource = open(); await read(token);
    }
}
