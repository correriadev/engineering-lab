using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{
    private static readonly Transfer Sample = new(new(new("a")), new(new("b")), new(8000));

    private sealed class AuditFormat : IReceiptFormat
    {
        public string Format(Transfer p) => $"{p.From.Account.Value}>{p.To.Account.Value}:{p.Amount.Cents}";
    }
    private static string CoupledDelivery(string channel, string format, Transfer p) =>
        (channel, format) switch
        {
            ("app", "audit") => new AuditFormat().Format(p),
            ("app", "compact") or ("email", "compact") => new CompactFormat().Format(p),
            _ => throw new NotSupportedException()
        };

    [Fact]
    public void FactoryMethodLetsIssuerChooseFormat()
    {
        ReceiptIssuer[] issuers = [new CompactIssuer(), new AuditIssuer()];
        Assert.Equal(new[] { "B;8000", "A>B:8000" }, issuers.Select(i => i.Issue(Sample)));
        Assert.Throws<NotSupportedException>(() => CoupledDelivery("email", "audit", Sample));
    }
    private sealed class AuditIssuer : ReceiptIssuer
    {
        protected override IReceiptFormat CreateFormat() => new AuditFormat();
    }
}
