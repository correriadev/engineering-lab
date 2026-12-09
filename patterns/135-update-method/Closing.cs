namespace InstantPayments.Lessons.Operations.Closing;

public sealed record SimPayment(int Id, int Due, bool Settled)
{
    public SimPayment Update(int tick) => this with { Settled = Settled || tick >= Due };
}
