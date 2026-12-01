namespace Pix.Fundamentals;

// The account owns the invariant. A caller sees available funds; it cannot replace them.
public sealed class AvailableFunds(long opening)
{
    public long Cents { get; private set; } = opening >= 0 ? opening : throw new ArgumentOutOfRangeException(nameof(opening));
    public bool TryReserve(long amount)
    {
        if (amount <= 0 || amount > Cents) return false;
        Cents -= amount;
        return true;
    }
}

public interface IAmountPolicy { bool Accepts(long amount); }
public sealed class PositiveAmount : IAmountPolicy { public bool Accepts(long amount) => amount > 0; }
public sealed class UpTo(long ceiling) : IAmountPolicy { public bool Accepts(long amount) => amount <= ceiling; }

public sealed class ReservationService(IEnumerable<IAmountPolicy> policies)
{
    public bool TryReserve(AvailableFunds funds, long cents) =>
        policies.All(policy => policy.Accepts(cents)) && funds.TryReserve(cents);
}

// Each specialized exporter shares the same contract across assembly boundaries.
public abstract class ReceiptExporter
{
    public string Export(long cents)
    {
        if (cents <= 0) throw new ArgumentOutOfRangeException(nameof(cents));
        return Format(cents);
    }

    protected abstract string Format(long cents);
    internal static string Currency => "BRL";
    protected internal static int Scale => 2;
    private protected static int CentsPerReal => 100;
}

public sealed class TextReceipt : ReceiptExporter
{
    protected override string Format(long cents) =>
        string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1:F2}", Currency, (decimal)cents / CentsPerReal);
}
