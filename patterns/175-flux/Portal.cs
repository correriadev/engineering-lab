namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);

public sealed class ActionStore
{
    private readonly List<PaymentView> actions = [];
    public PaymentView? Current { get; private set; }
    public IReadOnlyList<PaymentView> Actions => actions.AsReadOnly();
    public void Dispatch(PaymentView action)
    {
        actions.Add(action);
        if (Current == null || action.Id == Current.Id && action.Version > Current.Version)
            Current = action;
    }
}
