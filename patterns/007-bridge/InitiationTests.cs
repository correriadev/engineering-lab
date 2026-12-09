using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{
    private static readonly Transfer Sample = new(new(new("a")), new(new("b")), new(8000));

    [Fact]
    public void BridgeAddsFormatAcrossTwoChannels()
    {
        List<string> app = [], email = [];
        foreach (var channel in new[] { app, email })
            new ReceiptDelivery(new AuditFormat(), channel.Add).Deliver(Sample);
        Assert.Equal("A>B:8000", Assert.Single(app));
        Assert.Equal(app, email);
        Assert.Throws<NotSupportedException>(() => CoupledDelivery("email", "audit", Sample));
    }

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
}
