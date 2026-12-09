namespace InstantPayments.Lessons.Core.Contracts;

public sealed record StoredPayment(string Id, long Cents, string InternalReservationKey);
public sealed record PaymentView(string Id, long Cents)
{
    public static PaymentView From(StoredPayment row) => new(row.Id, row.Cents);
}
