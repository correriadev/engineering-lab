using InstantPayments.Lessons.Core.Persistence;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Entry Row = new("P1", "B", 8000, 1);

    private static void Persistent(Action<DaoFactory> test)
    {
        var dir = Directory.CreateTempSubdirectory("instant-payment-events-");
        try { test(new DaoFactory(Path.Combine(dir.FullName, "events.db"))); }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void IdempotentConsumerRecordsEffectAndInboxTogether()
    {
        Persistent(factory =>
        {
            using (var db = factory.Open()) factory.For(db).Consume("E1", Row);
            using var restarted = factory.Open();
            factory.For(restarted).Consume("E1", Row);
            Assert.Equal(8000, restarted.Scalar("SELECT sum(cents) FROM debits"));
            // Split-commit inbox crash window: retry sees the marker, but financial effect never landed.
            restarted.Execute("INSERT INTO inbox VALUES('E2')");
            factory.For(restarted).Consume("E2", Row with { Id = "P2" });
            Assert.Equal(0, restarted.Scalar("SELECT count(*) FROM debits WHERE id='P2'"));
        });
    }
}
