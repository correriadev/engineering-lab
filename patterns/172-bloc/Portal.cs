namespace InstantPayments.Lessons.Operations.Portal;

public sealed class SubmitBloc(Func<Guid> nextId)
{
    public Guid? InFlight { get; private set; }
    public Guid Submit() => InFlight ??= nextId();
    public void Finish(Guid payment) { if (InFlight == payment) InFlight = null; }
}
