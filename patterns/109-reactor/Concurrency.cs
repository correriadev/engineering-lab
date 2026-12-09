namespace InstantPayments.Lessons.Operations.Concurrency;
public static class Reactor
{
    public static Task Dispatch(IEnumerable<Func<Task>> events) =>
        Task.WhenAll(events.Select(next => next()));
}
